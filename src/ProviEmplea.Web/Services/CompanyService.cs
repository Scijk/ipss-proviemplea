using Microsoft.EntityFrameworkCore;
using ProviEmplea.Web.Contracts.Company;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Data.Entities;

namespace ProviEmplea.Web.Services;

public sealed class CompanyService(ProviEmpleaDbContext db)
{
    private static readonly IReadOnlyList<CompanyCatalogOption> RegistrationIndustries =
    [
        new(1, "Tecnología"), new(2, "Salud"), new(3, "Educación"),
        new(4, "Comercio"), new(5, "Construcción"), new(6, "Gastronomía"),
        new(7, "Finanzas"), new(8, "Legal"), new(9, "Marketing"), new(10, "Logística")
    ];

    private static readonly IReadOnlyList<CompanyCatalogOption> RegistrationCompanyTypes =
    [
        new(1, "Contratación directa"), new(2, "EST"), new(3, "Outsourcing")
    ];

    public async Task<CompanyProfileResponse?> GetProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await db.CompanyUsers
            .AsNoTracking()
            .Where(membership => membership.UserId == userId &&
                                 membership.User.DeletedAt == null &&
                                 membership.Company.DeletedAt == null)
            .Select(membership => new CompanyProfileResponse(
                membership.CompanyId,
                membership.Company.TaxId,
                membership.Company.Name,
                membership.Company.Presentation,
                membership.Company.Benefits,
                membership.User.Email,
                membership.FullName,
                membership.ContactPhone,
                membership.Company.IndustryId,
                membership.Company.CompanyTypeId,
                membership.Company.Industry.Name,
                membership.Company.CompanyType.Name,
                membership.Company.Address,
                membership.Company.CommuneId,
                membership.Company.Commune.Name,
                membership.Company.Phone,
                membership.Company.Website,
                membership.FirstNames,
                membership.LastNames,
                membership.Position,
                membership.Company.MunicipalityStatus))
            .SingleOrDefaultAsync(cancellationToken);
        if (profile is null)
        {
            return null;
        }

        return profile with
        {
            Rubro = RegistrationIndustries.SingleOrDefault(item => item.Id == profile.IdRubro)?.Name ?? profile.Rubro,
            TipoEmpresa = RegistrationCompanyTypes.SingleOrDefault(item => item.Id == profile.IdTipoEmpresa)?.Name
                ?? profile.TipoEmpresa
        };
    }

    public async Task<CompanyProfileResponse?> UpdateProfileAsync(
        Guid userId,
        UpdateCompanyProfileRequest request,
        CancellationToken cancellationToken)
    {
        var membership = await db.CompanyUsers
            .Include(item => item.Company)
            .SingleOrDefaultAsync(
                item => item.UserId == userId &&
                        item.User.DeletedAt == null &&
                        item.Company.DeletedAt == null,
                cancellationToken);
        if (membership is null)
        {
            return null;
        }

        if (!await db.Communes.AnyAsync(commune => commune.Id == request.IdComuna, cancellationToken) ||
            !await db.Industries.AnyAsync(industry => industry.Id == request.IdRubro, cancellationToken) ||
            !await db.CompanyTypes.AnyAsync(type => type.Id == request.IdTipoEmpresa, cancellationToken))
        {
            throw new InvalidRegistrationReferenceException("La comuna, rubro o tipo de empresa indicado no existe.");
        }

        membership.Company.Name = request.NombreEmpresa.Trim();
        membership.Company.IndustryId = request.IdRubro;
        membership.Company.CompanyTypeId = request.IdTipoEmpresa;
        membership.Company.Address = request.Direccion.Trim();
        membership.Company.CommuneId = request.IdComuna;
        membership.Company.Phone = request.TelefonoEmpresa.Trim();
        membership.Company.Website = CleanOptionalText(request.SitioWeb);
        membership.Company.Presentation = CleanOptionalText(request.Presentacion);
        membership.Company.Benefits = CleanOptionalText(request.Beneficios);
        membership.FirstNames = request.NombresContacto.Trim();
        membership.LastNames = request.ApellidosContacto.Trim();
        membership.Position = request.CargoContacto.Trim();
        membership.FullName = $"{membership.FirstNames} {membership.LastNames}";
        membership.ContactPhone = request.TelefonoContacto.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return await GetProfileAsync(userId, cancellationToken);
    }

    public async Task<(IReadOnlyList<CompanyCatalogOption> Industries,
        IReadOnlyList<CompanyCatalogOption> Types, IReadOnlyList<CommuneCatalogOption> Communes)>
        GetRegistrationCatalogsAsync(CancellationToken cancellationToken)
    {
        var communes = await db.Communes.AsNoTracking()
            .OrderBy(item => item.RegionName).ThenBy(item => item.Name)
            .Select(item => new CommuneCatalogOption(item.Id, item.Name, item.RegionName))
            .ToListAsync(cancellationToken);
        return (RegistrationIndustries, RegistrationCompanyTypes, communes);
    }

    public async Task<CompanyValidationResponse?> GetValidationStatusAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await db.CompanyUsers.AsNoTracking()
            .Where(membership => membership.UserId == userId && membership.Company.DeletedAt == null)
            .Select(membership => new CompanyValidationResponse(
                membership.CompanyId,
                membership.Company.Name,
                membership.Company.TaxId,
                membership.User.Email,
                membership.Company.MunicipalityStatus,
                membership.Company.ResubmissionCount,
                membership.Company.ValidationHistory.OrderByDescending(item => item.CreatedAt)
                    .Select(item => item.Reason).FirstOrDefault(),
                membership.Company.ValidationHistory.OrderByDescending(item => item.CreatedAt)
                    .Select(item => item.Comment).FirstOrDefault(),
                membership.Company.ValidationHistory
                    .Where(item => item.Status == CompanyValidationStatus.Validated)
                    .OrderByDescending(item => item.CreatedAt)
                    .Select(item => (DateTime?)item.CreatedAt)
                    .FirstOrDefault()))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CompanyReviewResponse>> GetPendingReviewsAsync(
        CancellationToken cancellationToken)
    {
        var companies = await db.Companies.AsNoTracking()
            .Where(company => company.DeletedAt == null &&
                              company.MunicipalityStatus != CompanyValidationStatus.Validated)
            .OrderBy(company => company.CreatedAt)
            .Select(company => new CompanyReviewResponse(
                company.Id,
                company.Name,
                company.TaxId,
                company.Users.Select(user => user.User.Email).FirstOrDefault()!,
                company.Users.Select(user => user.FullName).FirstOrDefault()!,
                company.Users.Select(user => user.ContactPhone).FirstOrDefault()!,
                company.Industry.Name,
                company.CompanyType.Name,
                company.Address,
                company.Commune.Name,
                company.Phone,
                company.Website,
                company.Presentation,
                company.IndustryId,
                company.CompanyTypeId,
                company.MunicipalityStatus,
                company.ResubmissionCount,
                company.ValidationHistory.OrderByDescending(item => item.CreatedAt)
                    .Select(item => item.Reason).FirstOrDefault(),
                company.ValidationHistory.OrderByDescending(item => item.CreatedAt)
                    .Select(item => item.Comment).FirstOrDefault(),
                company.CreatedAt,
                company.AssignedStaffUserId,
                company.AssignedAt,
                company.AssignedStaffUser == null ? null : company.AssignedStaffUser.Email))
            .ToListAsync(cancellationToken);
        return companies.Select(company => company with
        {
            Industry = RegistrationIndustries.SingleOrDefault(item => item.Id == company.IdRubro)?.Name
                ?? company.Industry,
            CompanyType = RegistrationCompanyTypes.SingleOrDefault(item => item.Id == company.IdTipoEmpresa)?.Name
                ?? company.CompanyType
        }).ToList();
    }

    public async Task<CompanyReviewDetails?> GetPendingReviewDetailsAsync(
        Guid companyId,
        CancellationToken cancellationToken)
    {
        var company = (await GetPendingReviewsAsync(cancellationToken))
            .SingleOrDefault(item => item.CompanyId == companyId);
        if (company is null)
        {
            return null;
        }

        var history = await db.CompanyValidationHistory
            .AsNoTracking()
            .Where(item => item.CompanyId == companyId)
            .OrderByDescending(item => item.CreatedAt)
            .Select(item => new CompanyReviewHistoryItem(
                item.Status,
                item.Reason,
                item.Comment,
                item.CreatedAt,
                item.AdminUser == null ? null : item.AdminUser.Email))
            .ToListAsync(cancellationToken);

        return new CompanyReviewDetails(company, history);
    }

    public async Task<(bool Updated, string? Error, string? Status)> ReviewCompanyAsync(
        Guid companyId,
        Guid adminUserId,
        string action,
        string? reason,
        string? comment,
        CancellationToken cancellationToken)
    {
        var company = await db.Companies.SingleOrDefaultAsync(
            item => item.Id == companyId && item.DeletedAt == null,
            cancellationToken);
        if (company is null)
        {
            return (false, "No se encontró la empresa.", null);
        }

        if (action is not ("validar" or "rechazar" or "contacto"))
        {
            return (false, "La acción indicada no es válida.", null);
        }

        if (action != "validar" &&
            (string.IsNullOrWhiteSpace(reason) || string.IsNullOrWhiteSpace(comment)))
        {
            return (false, "El motivo y el comentario son obligatorios para rechazar o solicitar contacto.", null);
        }
        if (reason?.Length > 500 || comment?.Length > 2000)
        {
            return (false, "El motivo admite hasta 500 caracteres y el comentario hasta 2000.", null);
        }
        if (company.AssignedStaffUserId != adminUserId)
        {
            return (false, "Debes tomar el caso antes de registrar una decisión.", null);
        }

        var status = action switch
        {
            "validar" => CompanyValidationStatus.Validated,
            "contacto" => CompanyValidationStatus.ContactRequired,
            _ when company.ResubmissionCount >= 1 => CompanyValidationStatus.ContactRequired,
            _ => CompanyValidationStatus.Rejected
        };
        company.MunicipalityStatus = status;
        company.AssignedStaffUserId = null;
        company.AssignedAt = null;
        db.ReviewAssignmentHistory.Add(new ReviewAssignmentHistory
        {
            Id = Guid.NewGuid(),
            CaseType = "Empresa",
            CompanyId = companyId,
            AssignedStaffUserId = adminUserId,
            ActorUserId = adminUserId,
            Action = "Cerrado",
            CreatedAt = DateTime.UtcNow
        });
        db.CompanyValidationHistory.Add(new CompanyValidationHistory
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            Status = status,
            Reason = CleanOptionalText(reason),
            Comment = CleanOptionalText(comment),
            AdminUserId = adminUserId,
            CreatedAt = DateTime.UtcNow
        });
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return (false, "El caso cambió mientras intentabas registrar la decisión. Actualiza la página.", null);
        }

        return (true, null, status);
    }

    public async Task<(bool Updated, string? Error)> ResubmitAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var company = await db.CompanyUsers
            .Where(membership => membership.UserId == userId && membership.Company.DeletedAt == null)
            .Select(membership => membership.Company)
            .SingleOrDefaultAsync(cancellationToken);
        if (company is null)
        {
            return (false, "No se encontró el perfil de empresa.");
        }
        if (company.MunicipalityStatus != CompanyValidationStatus.Rejected ||
            company.ResubmissionCount != 0)
        {
            return (false, "Esta empresa no tiene reenvíos disponibles.");
        }

        company.ResubmissionCount = 1;
        company.MunicipalityStatus = CompanyValidationStatus.Pending;
        db.CompanyValidationHistory.Add(new CompanyValidationHistory
        {
            Id = Guid.NewGuid(),
            CompanyId = company.Id,
            Status = CompanyValidationStatus.Pending,
            Comment = "La empresa corrigió sus datos y reenvió la solicitud.",
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<bool> IsValidatedCompanyUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await db.CompanyUsers.AnyAsync(
            membership => membership.UserId == userId &&
                          membership.User.DeletedAt == null &&
                          membership.User.ValidationStatus == "Aprobado" &&
                          membership.Company.DeletedAt == null &&
                          membership.Company.MunicipalityStatus == CompanyValidationStatus.Validated,
            cancellationToken);
    }

    private static string? CleanOptionalText(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed record CompanyCatalogOption(int Id, string Name);
public sealed record CommuneCatalogOption(int Id, string Name, string RegionName);
public sealed record CompanyReviewDetails(
    CompanyReviewResponse Company,
    IReadOnlyList<CompanyReviewHistoryItem> History);
public sealed record CompanyReviewHistoryItem(
    string Status,
    string? Reason,
    string? Comment,
    DateTime CreatedAt,
    string? ProfessionalEmail);
