namespace ProviEmplea.Web.Data.Entities;

public sealed class User
{
    public Guid Id { get; set; }
    public int RoleId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string ValidationStatus { get; set; } = "Pendiente";
    public Guid? AssignedStaffUserId { get; set; }
    public DateTime? AssignedAt { get; set; }
    public int FailedLoginAttempts { get; set; }
    public DateTime? LockedUntil { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Role Role { get; set; } = null!;
    public Funcionario? StaffProfile { get; set; }
    public CompanyUser? CompanyMembership { get; set; }
    public TalentProfile? TalentProfile { get; set; }
    public User? AssignedStaffUser { get; set; }
}
