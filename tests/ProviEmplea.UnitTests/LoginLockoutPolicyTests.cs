using ProviEmplea.Web.Services;
using Xunit;

namespace ProviEmplea.UnitTests;

public sealed class LoginLockoutPolicyTests
{
    private static readonly DateTime Now = new(2026, 12, 22, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void LockoutStartsAtFifthFailedAttempt()
    {
        Assert.False(LoginLockoutPolicy.ShouldLock(4));
        Assert.True(LoginLockoutPolicy.ShouldLock(5));
    }

    [Fact]
    public void LockoutLastsFifteenMinutes()
    {
        Assert.Equal(Now.AddMinutes(15), LoginLockoutPolicy.CalculateLockedUntil(Now));
    }

    [Fact]
    public void AccountIsLockedOnlyWhileLockoutIsInTheFuture()
    {
        Assert.True(LoginLockoutPolicy.IsLocked(Now.AddMinutes(1), Now));
        Assert.False(LoginLockoutPolicy.IsLocked(Now, Now));
        Assert.False(LoginLockoutPolicy.IsLocked(Now.AddMinutes(-1), Now));
        Assert.False(LoginLockoutPolicy.IsLocked(null, Now));
    }
}

