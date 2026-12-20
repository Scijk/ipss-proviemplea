namespace ProviEmplea.Web.Data.Entities;

public sealed class Language
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<TalentLanguage> TalentLanguages { get; } = new List<TalentLanguage>();
}
