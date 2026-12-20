namespace ProviEmplea.Web.Data.Entities;

public sealed class TalentTraining
{
    public Guid Id { get; set; }
    public Guid TalentProfileId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string? Institution { get; set; }
    public int? CertificationYear { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public TalentProfile TalentProfile { get; set; } = null!;
}
