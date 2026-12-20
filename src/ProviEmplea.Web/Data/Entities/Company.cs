namespace ProviEmplea.Web.Data.Entities;

public sealed class Company
{
    public Guid Id { get; set; }
    public string TaxId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int IndustryId { get; set; }
    public int CompanyTypeId { get; set; }
    public string MunicipalityStatus { get; set; } = CompanyValidationStatus.Validated;
    public Guid? AssignedStaffUserId { get; set; }
    public DateTime? AssignedAt { get; set; }
    public string? Address { get; set; }
    public int? CommuneId { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public int ResubmissionCount { get; set; }
    public string? Presentation { get; set; }
    public string? Benefits { get; set; }
    public string? LogoUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ICollection<CompanyUser> Users { get; } = new List<CompanyUser>();
    public ICollection<RecruitmentRequest> RecruitmentRequests { get; } = new List<RecruitmentRequest>();
    public ICollection<CompanyValidationHistory> ValidationHistory { get; } = new List<CompanyValidationHistory>();
    public User? AssignedStaffUser { get; set; }
    public Commune Commune { get; set; } = null!;
    public Industry Industry { get; set; } = null!;
    public CompanyType CompanyType { get; set; } = null!;
}
