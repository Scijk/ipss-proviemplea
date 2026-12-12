namespace ProviEmplea.Web.Data.Entities;

public sealed class TalentIdentity
{
    public Guid TalentProfileId { get; set; }
    public string DocumentType { get; set; } = "RUT";
    public string DocumentNumber { get; set; } = string.Empty;
    public string? FirstNames { get; set; }
    public string? LastNames { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? ResidenceCommune { get; set; }
    public bool Hired { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public TalentProfile TalentProfile { get; set; } = null!;
}
