namespace ProviEmplea.Web.Data.Entities;

public sealed class TalentEducation
{
    public Guid Id { get; set; }
    public Guid TalentProfileId { get; set; }
    public string EducationLevel { get; set; } = string.Empty;
    public string? Career { get; set; }
    public string? Institution { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public TalentProfile TalentProfile { get; set; } = null!;
}
