namespace ProviEmplea.Web.Data.Entities;

public sealed class CompanyValidationHistory
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? Comment { get; set; }
    public Guid? AdminUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Company Company { get; set; } = null!;
    public User? AdminUser { get; set; }
}
