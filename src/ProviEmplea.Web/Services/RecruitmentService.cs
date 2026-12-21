using Microsoft.EntityFrameworkCore;
using ProviEmplea.Web.Contracts.Selection;
using ProviEmplea.Web.Contracts.Talent;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Data.Entities;

namespace ProviEmplea.Web.Services;

public sealed class RecruitmentService(ProviEmpleaDbContext db)
{
    private static readonly string[] ActiveStatuses = ["Solicitado", "Contactado", "Entrevista"];

    public async Task<IReadOnlyList<BlindTalentResponse>> GetBlindProfilesAsync(
        Guid companyUserId,
        string? search,
        string? educationLevel,
        int? competencyId,
        int? languageId,
        CancellationToken cancellationToken)
    {
        var companyId = await GetValidatedCompanyIdAsync(companyUserId, cancellationToken);
        if (companyId is null)
        {
            return [];
        }

        var query = GetAvailableTalentProfilesQuery();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(profile =>
                profile.Educations.Any(item =>
                    item.DeletedAt == null &&
                    ((item.Career != null && item.Career.Contains(term)) ||
                     (item.EducationLevel != null && item.EducationLevel.Contains(term)))) ||
                profile.Competencies.Any(item => item.Competency.Name.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(educationLevel))
        {
            query = query.Where(profile => profile.Educations.Any(item =>
                item.DeletedAt == null && item.EducationLevel == educationLevel));
        }

        if (competencyId.HasValue)
        {
            query = query.Where(profile => profile.Competencies.Any(item =>
                item.CompetencyId == competencyId.Value));
        }

        if (languageId.HasValue)
        {
            query = query.Where(profile => profile.Languages.Any(item =>
                item.LanguageId == languageId.Value));
        }

        return await ProjectBlindProfiles(query.OrderBy(profile => profile.Id), companyId.Value)
            .ToListAsync(cancellationToken);
    }

    public async Task<BlindTalentResponse?> GetBlindProfileAsync(
        Guid companyUserId,
        Guid profileId,
        CancellationToken cancellationToken)
    {
        var companyId = await GetValidatedCompanyIdAsync(companyUserId, cancellationToken);
        if (companyId is null)
        {
            return null;
        }

        return await ProjectBlindProfiles(
                GetAvailableTalentProfilesQuery().Where(profile => profile.Id == profileId),
                companyId.Value)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<(Guid? RequestId, string? Error)> CreateRequestAsync(
        Guid companyUserId,
        Guid talentProfileId,
        CancellationToken cancellationToken)
    {
        var companyId = await db.CompanyUsers
            .Where(membership => membership.UserId == companyUserId &&
                                membership.User.DeletedAt == null &&
                                membership.User.ValidationStatus == "Aprobado" &&
                                membership.Company.DeletedAt == null &&
                                membership.Company.MunicipalityStatus == CompanyValidationStatus.Validated)
            .Select(membership => (Guid?)membership.CompanyId)
            .SingleOrDefaultAsync(cancellationToken);
        if (companyId is null)
        {
            return (null, "No se encontró una empresa habilitada para esta cuenta.");
        }

        var profileAvailable = await db.TalentProfiles.AnyAsync(
            profile => profile.Id == talentProfileId &&
                       profile.DeletedAt == null &&
                       profile.User.DeletedAt == null &&
                       profile.User.ValidationStatus == "Aprobado" &&
                       profile.WorkExperiences.Any(experience => experience.DeletedAt == null),
            cancellationToken);
        if (!profileAvailable)
        {
            return (null, "El perfil no está disponible en la vitrina.");
        }

        var hasActiveRequest = await db.RecruitmentRequests.AnyAsync(
            request => request.CompanyId == companyId &&
                       request.TalentProfileId == talentProfileId &&
                       ActiveStatuses.Contains(request.Status.Name),
            cancellationToken);
        if (hasActiveRequest)
        {
            return (null, "Ya existe una solicitud activa para este perfil.");
        }

        var request = new RecruitmentRequest
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId.Value,
            TalentProfileId = talentProfileId,
            StatusId = 1
        };
        db.RecruitmentRequests.Add(request);
        db.RecruitmentRequestHistories.Add(new RecruitmentRequestHistory
        {
            Id = Guid.NewGuid(),
            RecruitmentRequestId = request.Id,
            StatusId = request.StatusId,
            EventType = "Solicitud creada",
            ActorUserId = companyUserId,
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken);
        return (request.Id, null);
    }

    public async Task<IReadOnlyList<RecruitmentRequestResponse>> GetCompanyRequestsAsync(
        Guid companyUserId,
        CancellationToken cancellationToken)
    {
        var requests = await db.RecruitmentRequests
            .AsNoTracking()
            .Where(request => request.Company.Users.Any(user => user.UserId == companyUserId))
            .OrderByDescending(request => request.CreatedAt)
            .Select(request => new
            {
                request.Id,
                request.TalentProfileId,
                CompanyName = request.Company.Name,
                StatusName = request.Status.Name,
                request.CreatedAt,
                request.UpdatedAt
            })
            .ToListAsync(cancellationToken);
        var history = await GetStatusHistoryAsync(requests.Select(request => request.Id).ToArray(), cancellationToken);
        return requests.Select(request => new RecruitmentRequestResponse(
            request.Id,
            request.TalentProfileId,
            request.CompanyName,
            request.StatusName,
            request.CreatedAt,
            request.UpdatedAt,
            history.GetValueOrDefault(request.Id, []))).ToList();
    }

    public async Task<IReadOnlyList<RecruitmentRequestResponse>> GetTalentRequestsAsync(
        Guid talentUserId,
        CancellationToken cancellationToken)
    {
        var requests = await db.RecruitmentRequests
            .AsNoTracking()
            .Where(request => request.TalentProfile.UserId == talentUserId)
            .OrderByDescending(request => request.CreatedAt)
            .Select(request => new
            {
                request.Id,
                request.TalentProfileId,
                CompanyName = request.Company.Name,
                StatusName = request.Status.Name,
                request.CreatedAt,
                request.UpdatedAt
            })
            .ToListAsync(cancellationToken);
        var history = await GetStatusHistoryAsync(requests.Select(request => request.Id).ToArray(), cancellationToken);
        return requests.Select(request => new RecruitmentRequestResponse(
            request.Id,
            request.TalentProfileId,
            request.CompanyName,
            request.StatusName,
            request.CreatedAt,
            request.UpdatedAt,
            history.GetValueOrDefault(request.Id, []))).ToList();
    }

    public Task<int> GetActiveRequestsCountAsync(CancellationToken cancellationToken) =>
        db.RecruitmentRequests.CountAsync(request => ActiveStatuses.Contains(request.Status.Name), cancellationToken);

    public async Task<IReadOnlyList<AdminRecruitmentRequestResponse>> GetAllRequestsAsync(
        CancellationToken cancellationToken)
    {
        var requests = await db.RecruitmentRequests
            .AsNoTracking()
            .OrderByDescending(request => request.CreatedAt)
            .Select(request => new
            {
                request.Id,
                request.TalentProfileId,
                CompanyName = request.Company.Name,
                request.Company.TaxId,
                StatusName = request.Status.Name,
                request.InternalNotes,
                request.CreatedAt,
                request.UpdatedAt
            })
            .ToListAsync(cancellationToken);
        var history = await GetAdminHistoryAsync(requests.Select(request => request.Id).ToArray(), cancellationToken);
        return requests.Select(request => new AdminRecruitmentRequestResponse(
            request.Id,
            request.TalentProfileId,
            request.CompanyName,
            request.TaxId,
            request.StatusName,
            request.InternalNotes,
            request.CreatedAt,
            request.UpdatedAt,
            history.GetValueOrDefault(request.Id, []),
            GetAllowedStates(request.StatusName))).ToList();
    }

    public async Task<(bool Updated, string? Error)> UpdateRequestAsync(
        Guid requestId,
        string newStatus,
        string? internalNotes,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        if (internalNotes?.Length > 4000)
        {
            return (false, "Las notas no pueden superar los 4000 caracteres.");
        }

        var request = await db.RecruitmentRequests
            .Include(item => item.Status)
            .SingleOrDefaultAsync(item => item.Id == requestId, cancellationToken);
        if (request is null)
        {
            return (false, "Solicitud no encontrada.");
        }

        var status = await db.RecruitmentStatuses
            .SingleOrDefaultAsync(item => item.Name == newStatus, cancellationToken);
        if (status is null)
        {
            return (false, "El estado de seguimiento no existe.");
        }

        var statusChanged = request.StatusId != status.Id;
        if (statusChanged && !IsTransitionAllowed(request.Status.Name, status.Name))
        {
            return (false, $"No se permite cambiar de '{request.Status.Name}' a '{status.Name}'.");
        }

        var normalizedNotes = string.IsNullOrWhiteSpace(internalNotes) ? null : internalNotes.Trim();
        var notesChanged = request.InternalNotes != normalizedNotes;
        if (!statusChanged && !notesChanged)
        {
            return (true, null);
        }

        var now = DateTime.UtcNow;
        if (statusChanged)
        {
            var previousStatusId = request.StatusId;
            request.StatusId = status.Id;
            db.RecruitmentRequestHistories.Add(new RecruitmentRequestHistory
            {
                Id = Guid.NewGuid(),
                RecruitmentRequestId = request.Id,
                PreviousStatusId = previousStatusId,
                StatusId = status.Id,
                EventType = "Estado actualizado",
                ActorUserId = actorUserId,
                CreatedAt = now
            });
        }

        if (notesChanged)
        {
            request.InternalNotes = normalizedNotes;
            db.RecruitmentRequestHistories.Add(new RecruitmentRequestHistory
            {
                Id = Guid.NewGuid(),
                RecruitmentRequestId = request.Id,
                StatusId = request.StatusId,
                EventType = "Nota interna actualizada",
                InternalNote = normalizedNotes,
                ActorUserId = actorUserId,
                CreatedAt = now
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    private async Task<Dictionary<Guid, IReadOnlyList<RecruitmentStatusHistoryResponse>>> GetStatusHistoryAsync(
        Guid[] requestIds,
        CancellationToken cancellationToken)
    {
        if (requestIds.Length == 0)
        {
            return [];
        }

        var history = await db.RecruitmentRequestHistories
            .AsNoTracking()
            .Where(item => requestIds.Contains(item.RecruitmentRequestId) &&
                           item.EventType != "Nota interna actualizada")
            .OrderBy(item => item.CreatedAt)
            .Select(item => new
            {
                item.RecruitmentRequestId,
                item.EventType,
                PreviousStatus = item.PreviousStatus == null ? null : item.PreviousStatus.Name,
                Status = item.Status.Name,
                item.CreatedAt
            })
            .ToListAsync(cancellationToken);
        return history
            .GroupBy(item => item.RecruitmentRequestId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<RecruitmentStatusHistoryResponse>)group.Select(item =>
                    new RecruitmentStatusHistoryResponse(
                        item.EventType,
                        item.PreviousStatus,
                        item.Status,
                        item.CreatedAt)).ToList());
    }

    private async Task<Dictionary<Guid, IReadOnlyList<AdminRecruitmentHistoryResponse>>> GetAdminHistoryAsync(
        Guid[] requestIds,
        CancellationToken cancellationToken)
    {
        if (requestIds.Length == 0)
        {
            return [];
        }

        var history = await db.RecruitmentRequestHistories
            .AsNoTracking()
            .Where(item => requestIds.Contains(item.RecruitmentRequestId))
            .OrderBy(item => item.CreatedAt)
            .Select(item => new
            {
                item.RecruitmentRequestId,
                item.EventType,
                PreviousStatus = item.PreviousStatus == null ? null : item.PreviousStatus.Name,
                Status = item.Status.Name,
                item.InternalNote,
                Actor = item.ActorUser == null ? null : item.ActorUser.Email,
                item.CreatedAt
            })
            .ToListAsync(cancellationToken);
        return history
            .GroupBy(item => item.RecruitmentRequestId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<AdminRecruitmentHistoryResponse>)group.Select(item =>
                    new AdminRecruitmentHistoryResponse(
                        item.EventType,
                        item.PreviousStatus,
                        item.Status,
                        item.InternalNote,
                        item.Actor,
                        item.CreatedAt)).ToList());
    }

    private IQueryable<TalentProfile> GetAvailableTalentProfilesQuery() =>
        db.TalentProfiles
            .AsNoTracking()
            .Where(profile => profile.DeletedAt == null &&
                              profile.User.DeletedAt == null &&
                              profile.User.ValidationStatus == "Aprobado" &&
                              profile.WorkExperiences.Any(experience => experience.DeletedAt == null));

    private IQueryable<BlindTalentResponse> ProjectBlindProfiles(
        IQueryable<TalentProfile> profiles,
        Guid companyId) =>
        profiles.Select(profile => new BlindTalentResponse(
            profile.Id,
            profile.Educations
                .Where(item => item.DeletedAt == null)
                .OrderByDescending(item => item.CompletionDate)
                .Select(item => new BlindEducationResponse(
                    item.EducationLevel,
                    item.Career,
                    item.Institution,
                    item.CompletionDate))
                .ToList(),
            profile.Trainings
                .Where(item => item.DeletedAt == null)
                .OrderByDescending(item => item.CertificationYear)
                .Select(item => new BlindTrainingResponse(
                    item.CourseName,
                    item.Institution,
                    item.CertificationYear))
                .ToList(),
            profile.WorkExperiences
                .Where(item => item.DeletedAt == null)
                .OrderByDescending(item => item.StartDate)
                .Select(item => new BlindWorkExperienceResponse(
                    item.EmployerName,
                    item.JobTitle,
                    item.StartDate,
                    item.EndDate))
                .ToList(),
            profile.Competencies
                .OrderBy(item => item.Competency.Name)
                .Select(item => new TalentCompetencyResponse(item.CompetencyId, item.Competency.Name))
                .ToList(),
            profile.Languages
                .OrderBy(item => item.Language.Name)
                .Select(item => new TalentLanguageResponse(
                    item.LanguageId,
                    item.Language.Name,
                    item.ProficiencyLevel))
                .ToList(),
            profile.DesiredWorkSchedule,
            profile.DesiredWorkModality,
            profile.RecruitmentRequests.Any(request =>
                request.CompanyId == companyId &&
                ActiveStatuses.Contains(request.Status.Name))));

    private Task<Guid?> GetValidatedCompanyIdAsync(
        Guid companyUserId,
        CancellationToken cancellationToken) =>
        db.CompanyUsers
            .Where(membership => membership.UserId == companyUserId &&
                                 membership.User.DeletedAt == null &&
                                 membership.User.ValidationStatus == "Aprobado" &&
                                 membership.Company.DeletedAt == null &&
                                 membership.Company.MunicipalityStatus == CompanyValidationStatus.Validated)
            .Select(membership => (Guid?)membership.CompanyId)
            .SingleOrDefaultAsync(cancellationToken);

    private static bool IsTransitionAllowed(string current, string next) => current switch
    {
        "Solicitado" => next is "Contactado" or "Cerrado",
        "Contactado" => next is "Entrevista" or "No seleccionado" or "Cerrado",
        "Entrevista" => next is "Seleccionado" or "No seleccionado" or "Cerrado",
        "Seleccionado" or "No seleccionado" => next == "Cerrado",
        _ => false
    };

    private static IReadOnlyList<string> GetAllowedStates(string current) =>
        new[] { current }.Concat(current switch
        {
            "Solicitado" => ["Contactado", "Cerrado"],
            "Contactado" => ["Entrevista", "No seleccionado", "Cerrado"],
            "Entrevista" => ["Seleccionado", "No seleccionado", "Cerrado"],
            "Seleccionado" or "No seleccionado" => ["Cerrado"],
            _ => []
        }).Distinct().ToArray();
}
