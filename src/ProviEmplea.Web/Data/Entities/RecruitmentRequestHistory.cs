namespace ProviEmplea.Web.Data.Entities;

public sealed class RecruitmentRequestHistory
{
    public Guid Id { get; set; }
    public Guid RecruitmentRequestId { get; set; }
    public int? PreviousStatusId { get; set; }
    public int StatusId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? InternalNote { get; set; }
    public Guid? ActorUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public RecruitmentRequest RecruitmentRequest { get; set; } = null!;
    public RecruitmentStatus Status { get; set; } = null!;
    public RecruitmentStatus? PreviousStatus { get; set; }
    public User? ActorUser { get; set; }
}
