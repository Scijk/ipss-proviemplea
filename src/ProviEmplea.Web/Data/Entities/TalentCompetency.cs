namespace ProviEmplea.Web.Data.Entities;

public sealed class TalentCompetency
{
    public Guid TalentProfileId { get; set; }
    public int CompetencyId { get; set; }

    public TalentProfile TalentProfile { get; set; } = null!;
    public TechnicalCompetency Competency { get; set; } = null!;
}
