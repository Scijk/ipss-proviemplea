namespace ProviEmplea.Web.Data.Entities;

public sealed class ReviewAssignmentHistory
{
    public Guid Id { get; set; }
    public string CaseType { get; set; } = string.Empty;
    public Guid? TalentUserId { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid AssignedStaffUserId { get; set; }
    public Guid ActorUserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public User? TalentUser { get; set; }
    public Company? Company { get; set; }
    public User AssignedStaffUser { get; set; } = null!;
    public User ActorUser { get; set; } = null!;
}
