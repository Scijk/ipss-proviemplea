namespace ProviEmplea.Web.Services;

/// <summary>
/// Reglas de bloqueo temporal por cuenta tras intentos fallidos de inicio de sesión.
/// El bloqueo es por correo (cuenta), nunca por IP, y vence automáticamente.
/// </summary>
public static class LoginLockoutPolicy
{
    public const int MaxFailedAttempts = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    public static bool IsLocked(DateTime? lockedUntilUtc, DateTime nowUtc) =>
        lockedUntilUtc is { } lockedUntil && lockedUntil > nowUtc;

    public static bool ShouldLock(int failedAttempts) => failedAttempts >= MaxFailedAttempts;

    public static DateTime CalculateLockedUntil(DateTime nowUtc) => nowUtc.Add(LockoutDuration);
}

