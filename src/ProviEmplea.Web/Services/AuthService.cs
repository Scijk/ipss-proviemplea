using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BC = BCrypt.Net.BCrypt;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ProviEmplea.Web.Configuration;
using ProviEmplea.Web.Contracts.Auth;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Data.Entities;

namespace ProviEmplea.Web.Services;

public sealed class AuthService(
    ProviEmpleaDbContext db,
    IOptions<JwtSettings> jwtSettings)
{
    private const int TalentRoleId = 2;
    private const int CompanyRoleId = 3;
    private const string PendingStatus = "Pendiente";
    private const string ApprovedStatus = "Aprobado";

    public async Task<LoginAttempt?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Correo);
        var user = await db.Users
            .SingleOrDefaultAsync(
                candidate => candidate.Email == email && candidate.DeletedAt == null,
                cancellationToken);

        if (user is null)
        {
            return null;
        }

        var nowUtc = DateTime.UtcNow;
        if (LoginLockoutPolicy.IsLocked(user.LockedUntil, nowUtc))
        {
            // Mismo mensaje genérico que una clave errónea: no revela que la cuenta está bloqueada.
            return null;
        }

        if (!BC.Verify(request.Password, user.PasswordHash))
        {
            await RegisterFailedLoginAsync(user, nowUtc, cancellationToken);
            return null;
        }

        await ClearLoginFailuresAsync(user, cancellationToken);

        CompanyLoginStatus? companyStatus = null;
        if (user.RoleId == CompanyRoleId)
        {
            companyStatus = await db.CompanyUsers
                .AsNoTracking()
                .Where(membership => membership.UserId == user.Id &&
                                     membership.Company.DeletedAt == null)
                .Select(membership => new CompanyLoginStatus(
                    membership.Company.MunicipalityStatus,
                    membership.Company.Name,
                    membership.Company.ValidationHistory
                        .OrderByDescending(history => history.CreatedAt)
                        .Select(history => history.Reason)
                        .FirstOrDefault(),
                    membership.Company.ValidationHistory
                        .OrderByDescending(history => history.CreatedAt)
                        .Select(history => history.Comment)
                        .FirstOrDefault(),
                    membership.Company.ValidationHistory
                        .OrderByDescending(history => history.CreatedAt)
                        .Select(history => (DateTime?)history.CreatedAt)
                        .FirstOrDefault()))
                .SingleOrDefaultAsync(cancellationToken);
        }

        var authenticatedUser = new AuthenticatedUser(
            user.Id, user.Email, user.RoleId, user.ValidationStatus, companyStatus?.Status);
        var canAccess = user.RoleId != CompanyRoleId ||
                        companyStatus?.Status == CompanyValidationStatus.Validated;
        return new LoginAttempt(authenticatedUser, canAccess, companyStatus);
    }

    public async Task<string> CreateTokenAsync(AuthenticatedUser user, CancellationToken cancellationToken)
    {
        var role = await db.Roles
            .Where(candidate => candidate.Id == user.IdRol)
            .Select(candidate => candidate.Name)
            .SingleAsync(cancellationToken);
        var staffProfile = await db.StaffProfiles
            .AsNoTracking()
            .Where(profile => profile.UserId == user.IdUsuario && profile.Active)
            .Select(profile => new { profile.Nombres, profile.Apellidos })
            .SingleOrDefaultAsync(cancellationToken);
        var staffName = staffProfile is null
            ? null
            : string.Join(" ", new[] { staffProfile.Nombres, staffProfile.Apellidos }
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name!.Trim()));
        var settings = jwtSettings.Value;
        var now = DateTime.UtcNow;
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.IdUsuario.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString()),
            new Claim(ClaimTypes.Email, user.Correo),
            new Claim(ClaimTypes.Role, role),
            new Claim("id_usuario", user.IdUsuario.ToString()),
            new Claim("id_rol", user.IdRol.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            new Claim("estado_validacion", user.EstadoValidacion)
        };
        if (user.EstadoValidacionMunicipal is not null)
        {
            claims.Add(new Claim("estado_validacion_municipal", user.EstadoValidacionMunicipal));
        }
        if (!string.IsNullOrWhiteSpace(staffName))
        {
            claims.Add(new Claim("nombre_funcionario", staffName));
        }
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(settings.ExpiresMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<RegisteredUser?> RegisterTalentAsync(
        RegisterTalentRequest request,
        CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Correo);
        if (await db.Users.AnyAsync(user => user.Email == email, cancellationToken))
        {
            return null;
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            RoleId = TalentRoleId,
            Email = email,
            PasswordHash = BC.HashPassword(request.Password, workFactor: 10),
            ValidationStatus = PendingStatus
        };
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return new RegisteredUser(user.Id, user.Email, user.ValidationStatus);
    }

    /// <summary>
    /// Paso 1 del registro de talento: crea la cuenta y el perfil con los datos de identidad
    /// en una sola transacción. La cuenta queda pendiente hasta que la OMIL valide el certificado.
    /// </summary>
    public async Task<TalentRegistrationResult> RegisterTalentWithIdentityAsync(
        TalentIdentityRegistration request,
        CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Correo);
        var rut = ChileanNationalId.NormalizeAndValidate(request.Rut);
        if (rut is null)
        {
            return TalentRegistrationResult.Failed(TalentRegistrationError.InvalidRut);
        }

        if (await db.Users.AnyAsync(user => user.Email == email, cancellationToken))
        {
            return TalentRegistrationResult.Failed(TalentRegistrationError.EmailTaken);
        }

        if (await db.TalentProfiles.AnyAsync(
                profile => profile.NationalId == rut && profile.DeletedAt == null,
                cancellationToken))
        {
            return TalentRegistrationResult.Failed(TalentRegistrationError.RutTaken);
        }

        var passwordHash = BC.HashPassword(request.Password, workFactor: 10);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var user = new User
        {
            Id = Guid.NewGuid(),
            RoleId = TalentRoleId,
            Email = email,
            PasswordHash = passwordHash,
            ValidationStatus = PendingStatus
        };
        db.Users.Add(user);

         var talentProfile = new TalentProfile
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            FullName = $"{request.Nombres.Trim()} {request.Apellidos.Trim()}",
            NationalId = rut,
            Phone = request.Telefono.Trim(),
            BirthDate = request.FechaNacimiento.Date
        };
        db.TalentProfiles.Add(talentProfile);
        db.TalentIdentities.Add(new TalentIdentity
        {
            TalentProfileId = talentProfile.Id,
            DocumentType = "RUT",
            DocumentNumber = rut,
            FirstNames = request.Nombres.Trim(),
            LastNames = request.Apellidos.Trim(),
            BirthDate = request.FechaNacimiento.Date,
            Phone = request.Telefono.Trim(),
            Hired = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return TalentRegistrationResult.Succeeded(
            new AuthenticatedUser(user.Id, user.Email, user.RoleId, user.ValidationStatus));
    }

    public async Task<RegisteredUser?> RegisterCompanyAsync(
        RegisterCompanyRequest request,
        CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Correo);
        var taxId = ChileanNationalId.NormalizeAndValidate(request.RutEmpresa);
        if (taxId is null)
        {
            throw new InvalidRegistrationReferenceException(
                "El RUT de la empresa no es válido.");
        }
        if (await db.Users.AnyAsync(user => user.Email == email, cancellationToken) ||
            await db.Companies.AnyAsync(company => company.TaxId == taxId, cancellationToken))
        {
            return null;
        }

        var industryId = request.IdRubro;
        var companyTypeId = request.IdTipoEmpresa;
        var referencesExist = await db.Industries.AnyAsync(item => item.Id == industryId, cancellationToken) &&
                              await db.CompanyTypes.AnyAsync(item => item.Id == companyTypeId, cancellationToken);
        if (!referencesExist)
        {
            throw new InvalidRegistrationReferenceException(
                "El rubro o tipo de empresa indicado no existe.");
        }
        if (!await db.Communes.AnyAsync(item => item.Id == request.IdComuna, cancellationToken))
        {
            throw new InvalidRegistrationReferenceException(
                "La comuna indicada no existe en el catálogo.");
        }
        if (!request.AceptaTerminos)
        {
            throw new InvalidRegistrationReferenceException(
                "Debes aceptar los términos y la política de privacidad.");
        }

        var passwordHash = BC.HashPassword(request.Password, workFactor: 10);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var user = new User
        {
            Id = Guid.NewGuid(),
            RoleId = CompanyRoleId,
            Email = email,
            PasswordHash = passwordHash,
            ValidationStatus = ApprovedStatus
        };
        var company = new Company
        {
            Id = Guid.NewGuid(),
            TaxId = taxId,
            Name = request.NombreEmpresa.Trim(),
            IndustryId = industryId,
            CompanyTypeId = companyTypeId,
            MunicipalityStatus = CompanyValidationStatus.Pending,
            Address = request.Direccion.Trim(),
            CommuneId = request.IdComuna,
            Phone = request.TelefonoEmpresa.Trim(),
            Website = string.IsNullOrWhiteSpace(request.SitioWeb) ? null : request.SitioWeb.Trim(),
            Presentation = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim()
        };
        db.Users.Add(user);
        db.Companies.Add(company);
        db.CompanyUsers.Add(new CompanyUser
        {
            UserId = user.Id,
            CompanyId = company.Id,
            FullName = $"{request.NombresContacto.Trim()} {request.ApellidosContacto.Trim()}",
            FirstNames = request.NombresContacto.Trim(),
            LastNames = request.ApellidosContacto.Trim(),
            Position = request.CargoContacto.Trim(),
            ContactPhone = request.TelefonoContacto.Trim(),
            TermsVersion = "BORRADOR-1.0",
            TermsAcceptedAt = DateTime.UtcNow
        });
        db.CompanyValidationHistory.Add(new CompanyValidationHistory
        {
            Id = Guid.NewGuid(),
            CompanyId = company.Id,
            Status = CompanyValidationStatus.Pending,
            Comment = "Solicitud de validación enviada.",
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new RegisteredUser(
            user.Id, user.Email, user.ValidationStatus, CompanyValidationStatus.Pending);
    }

    public Task<bool> IsEmailRegisteredAsync(string email, CancellationToken cancellationToken)
    {
        var normalizedEmail = NormalizeEmail(email);
        return db.Users.AnyAsync(
            user => user.Email == normalizedEmail,
            cancellationToken);
    }

    private async Task RegisterFailedLoginAsync(User user, DateTime nowUtc, CancellationToken cancellationToken)
    {
        // Un bloqueo ya vencido reinicia el conteo antes de registrar el nuevo fallo.
        var attemptsBefore = user.LockedUntil is null ? user.FailedLoginAttempts : 0;
        if (user.LockedUntil is not null)
        {
            await ClearLoginFailuresAsync(user, cancellationToken);
        }

        await db.Users
            .Where(candidate => candidate.Id == user.Id)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(candidate => candidate.FailedLoginAttempts,
                    candidate => candidate.FailedLoginAttempts + 1),
                cancellationToken);

        if (LoginLockoutPolicy.ShouldLock(attemptsBefore + 1))
        {
            var lockedUntil = LoginLockoutPolicy.CalculateLockedUntil(nowUtc);
            await db.Users
                .Where(candidate => candidate.Id == user.Id && candidate.LockedUntil == null)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(candidate => candidate.LockedUntil, lockedUntil),
                    cancellationToken);
        }
    }

    private async Task ClearLoginFailuresAsync(User user, CancellationToken cancellationToken)
    {
        if (user.FailedLoginAttempts == 0 && user.LockedUntil is null)
        {
            return;
        }

        await db.Users
            .Where(candidate => candidate.Id == user.Id)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(candidate => candidate.FailedLoginAttempts, 0)
                    .SetProperty(candidate => candidate.LockedUntil, (DateTime?)null),
                cancellationToken);
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}

public sealed record TalentIdentityRegistration(
    string Nombres,
    string Apellidos,
    string Rut,
    DateTime FechaNacimiento,
    string Telefono,
    string Correo,
    string Password);

public enum TalentRegistrationError
{
    None,
    InvalidRut,
    EmailTaken,
    RutTaken
}

public sealed record TalentRegistrationResult(AuthenticatedUser? User, TalentRegistrationError Error)
{
    public static TalentRegistrationResult Succeeded(AuthenticatedUser user) => new(user, TalentRegistrationError.None);
    public static TalentRegistrationResult Failed(TalentRegistrationError error) => new(null, error);
}

public sealed class InvalidRegistrationReferenceException(string message) : Exception(message)
{
}
