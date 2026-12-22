using BC = BCrypt.Net.BCrypt;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ProviEmplea.Web.Configuration;
using ProviEmplea.Web.Contracts.Auth;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Data.Entities;
using ProviEmplea.Web.Services;
using Xunit;

namespace ProviEmplea.UnitTests;

// Flujo real de AuthService.LoginAsync sobre SQLite en memoria (sin Oracle).
// Cada intento usa un DbContext nuevo, igual que una solicitud HTTP independiente.
public sealed class AuthLoginLockoutTests : IDisposable
{
    private const string Email = "talento.bloqueo@example.cl";
    private const string CorrectPassword = "ClaveCorrecta2026!";
    private const string WrongPassword = "ClaveIncorrecta2026!";
    private const int TalentRoleId = 2;

    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<ProviEmpleaDbContext> _options;

    public AuthLoginLockoutTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _options = new DbContextOptionsBuilder<ProviEmpleaDbContext>()
            .UseSqlite(_connection)
            .Options;

        // EnsureCreated no sirve: el mapeo usa tipos Oracle (VARCHAR2(36 CHAR)) que SQLite no acepta.
        // El login solo consulta USUARIOS, así que se crea esa tabla con sus columnas mapeadas.
        using var db = new ProviEmpleaDbContext(_options);
        db.Database.ExecuteSqlRaw("""
            CREATE TABLE USUARIOS (
                ID_USUARIO TEXT NOT NULL PRIMARY KEY,
                ID_ROL INTEGER NOT NULL,
                CORREO TEXT NOT NULL UNIQUE,
                PASSWORD_HASH TEXT NOT NULL,
                ESTADO_VALIDACION TEXT NOT NULL,
                ID_FUNCIONARIO_ASIGNADO TEXT NULL,
                FECHA_ASIGNACION TEXT NULL,
                INTENTOS_FALLIDOS INTEGER NOT NULL DEFAULT 0,
                BLOQUEADO_HASTA TEXT NULL,
                FECHA_CREACION TEXT NOT NULL,
                FECHA_ACTUALIZACION TEXT NOT NULL,
                FECHA_ELIMINACION TEXT NULL
            )
            """);
        db.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            RoleId = TalentRoleId,
            Email = Email,
            PasswordHash = BC.HashPassword(CorrectPassword, workFactor: 4),
            ValidationStatus = "Aprobado",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        db.SaveChanges();
    }

    [Fact]
    public async Task FiveFailedAttemptsLockAccountAndCorrectPasswordIsRejectedWhileLocked()
    {
        for (var i = 0; i < 5; i++)
        {
            Assert.Null(await LoginAsync(WrongPassword));
        }

        var state = await ReadStateAsync();
        Assert.Equal(5, state.Attempts);
        Assert.NotNull(state.LockedUntil);

        Assert.Null(await LoginAsync(CorrectPassword));

        // Los intentos durante el bloqueo no se cuentan ni extienden la ventana.
        var afterLockedAttempt = await ReadStateAsync();
        Assert.Equal(5, afterLockedAttempt.Attempts);
        Assert.Equal(state.LockedUntil, afterLockedAttempt.LockedUntil);
    }

    [Fact]
    public async Task FourFailedAttemptsDoNotLockAccount()
    {
        for (var i = 0; i < 4; i++)
        {
            Assert.Null(await LoginAsync(WrongPassword));
        }

        var state = await ReadStateAsync();
        Assert.Equal(4, state.Attempts);
        Assert.Null(state.LockedUntil);
        Assert.NotNull(await LoginAsync(CorrectPassword));
    }

    [Fact]
    public async Task SuccessfulLoginBeforeLockResetsFailedAttempts()
    {
        for (var i = 0; i < 4; i++)
        {
            Assert.Null(await LoginAsync(WrongPassword));
        }

        Assert.NotNull(await LoginAsync(CorrectPassword));
        var afterSuccess = await ReadStateAsync();
        Assert.Equal(0, afterSuccess.Attempts);
        Assert.Null(afterSuccess.LockedUntil);

        // Tras el reinicio, cuatro fallos nuevos aún no bloquean la cuenta.
        for (var i = 0; i < 4; i++)
        {
            Assert.Null(await LoginAsync(WrongPassword));
        }

        var afterNewFailures = await ReadStateAsync();
        Assert.Equal(4, afterNewFailures.Attempts);
        Assert.Null(afterNewFailures.LockedUntil);
        Assert.NotNull(await LoginAsync(CorrectPassword));
    }

    [Fact]
    public async Task ExpiredLockAllowsCorrectPasswordAndResetsCounter()
    {
        for (var i = 0; i < 5; i++)
        {
            Assert.Null(await LoginAsync(WrongPassword));
        }

        await ExpireLockAsync();

        Assert.NotNull(await LoginAsync(CorrectPassword));
        var state = await ReadStateAsync();
        Assert.Equal(0, state.Attempts);
        Assert.Null(state.LockedUntil);
    }

    [Fact]
    public async Task WrongPasswordAfterExpiredLockStartsNewCycle()
    {
        for (var i = 0; i < 5; i++)
        {
            Assert.Null(await LoginAsync(WrongPassword));
        }

        await ExpireLockAsync();

        // Primer fallo tras el vencimiento: nuevo ciclo, intento 1 de 5.
        Assert.Null(await LoginAsync(WrongPassword));
        var afterFirst = await ReadStateAsync();
        Assert.Equal(1, afterFirst.Attempts);
        Assert.Null(afterFirst.LockedUntil);

        for (var i = 0; i < 3; i++)
        {
            Assert.Null(await LoginAsync(WrongPassword));
        }

        var beforeFifth = await ReadStateAsync();
        Assert.Equal(4, beforeFifth.Attempts);
        Assert.Null(beforeFifth.LockedUntil);

        // Quinto fallo del nuevo ciclo: vuelve a bloquear.
        Assert.Null(await LoginAsync(WrongPassword));
        var relocked = await ReadStateAsync();
        Assert.Equal(5, relocked.Attempts);
        Assert.NotNull(relocked.LockedUntil);
        Assert.Null(await LoginAsync(CorrectPassword));
    }

    public void Dispose() => _connection.Dispose();

    private AuthService CreateService(ProviEmpleaDbContext db) =>
        new(db, Options.Create(new JwtSettings()));

    private async Task<LoginAttempt?> LoginAsync(string password)
    {
        await using var db = new ProviEmpleaDbContext(_options);
        return await CreateService(db).LoginAsync(
            new LoginRequest { Correo = Email, Password = password },
            CancellationToken.None);
    }

    private async Task<(int Attempts, DateTime? LockedUntil)> ReadStateAsync()
    {
        await using var db = new ProviEmpleaDbContext(_options);
        var user = await db.Users.AsNoTracking().SingleAsync(candidate => candidate.Email == Email);
        return (user.FailedLoginAttempts, user.LockedUntil);
    }

    private async Task ExpireLockAsync()
    {
        await using var db = new ProviEmpleaDbContext(_options);
        await db.Users
            .Where(candidate => candidate.Email == Email)
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                candidate => candidate.LockedUntil,
                DateTime.UtcNow.AddMinutes(-1)));
    }
}


