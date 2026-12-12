namespace ProviEmplea.Web.Data.Entities;

public sealed class Commune
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
    public ICollection<Company> Companies { get; } = new List<Company>();
}
