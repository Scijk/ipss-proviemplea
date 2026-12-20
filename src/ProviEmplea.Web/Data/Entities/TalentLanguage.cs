namespace ProviEmplea.Web.Data.Entities;

public sealed class TalentLanguage
{
    public Guid TalentProfileId { get; set; }
    public int LanguageId { get; set; }
    public string? ProficiencyLevel { get; set; }

    public TalentProfile TalentProfile { get; set; } = null!;
    public Language Language { get; set; } = null!;
}
