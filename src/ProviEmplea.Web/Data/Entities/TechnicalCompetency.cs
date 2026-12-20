namespace ProviEmplea.Web.Data.Entities;

public sealed class TechnicalCompetency
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }

    public ICollection<TalentCompetency> TalentCompetencies { get; } = new List<TalentCompetency>();
}
