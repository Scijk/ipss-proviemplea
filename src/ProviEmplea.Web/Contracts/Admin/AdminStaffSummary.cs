namespace ProviEmplea.Web.Contracts.Admin;

public sealed record AdminStaffSummary(
    Guid Id,
    string Email,
    string Role,
    string Status,
    DateTime CreatedAt,
    string? Rut,
    string? FullName);
