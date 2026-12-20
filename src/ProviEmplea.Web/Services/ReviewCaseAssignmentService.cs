using Microsoft.EntityFrameworkCore;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Data.Entities;

namespace ProviEmplea.Web.Services;

public sealed class ReviewCaseAssignmentService(ProviEmpleaDbContext db)
{
    public Task<ReviewAssignmentResult> TakeTalentAsync(
        Guid talentUserId,
        Guid staffUserId,
        CancellationToken cancellationToken) =>
        TakeAsync(
            talentUserId,
            staffUserId,
            "Talento",
            cancellationToken);

    public Task<ReviewAssignmentResult> TakeCompanyAsync(
        Guid companyId,
        Guid staffUserId,
        CancellationToken cancellationToken) =>
        TakeAsync(
            companyId,
            staffUserId,
            "Empresa",
            cancellationToken);

    public Task<ReviewAssignmentResult> ReleaseTalentAsync(
        Guid talentUserId,
        Guid actorUserId,
        CancellationToken cancellationToken) =>
        ReleaseAsync(talentUserId, actorUserId, "Talento", cancellationToken);

    public Task<ReviewAssignmentResult> ReleaseCompanyAsync(
        Guid companyId,
        Guid actorUserId,
        CancellationToken cancellationToken) =>
        ReleaseAsync(companyId, actorUserId, "Empresa", cancellationToken);

    private async Task<ReviewAssignmentResult> TakeAsync(
        Guid caseId,
        Guid staffUserId,
        string caseType,
        CancellationToken cancellationToken)
    {
        var staff = await db.Users.AsNoTracking().SingleOrDefaultAsync(
            user => user.Id == staffUserId &&
                    user.DeletedAt == null &&
                    (user.RoleId == 1 || user.RoleId == 4) &&
                    (user.StaffProfile == null || user.StaffProfile.Active),
            cancellationToken);
        if (staff is null)
        {
            return ReviewAssignmentResult.Failure("La cuenta de funcionario no está activa.");
        }

        if (caseType == "Talento")
        {
            var talent = await db.Users.SingleOrDefaultAsync(
                user => user.Id == caseId &&
                        user.RoleId == 2 &&
                        user.ValidationStatus == "Pendiente" &&
                        user.DeletedAt == null,
                cancellationToken);
            if (talent is null)
            {
                return ReviewAssignmentResult.Failure("El caso de talento ya no está pendiente.");
            }

            if (talent.AssignedStaffUserId.HasValue)
            {
                return talent.AssignedStaffUserId == staffUserId
                    ? ReviewAssignmentResult.Success
                    : ReviewAssignmentResult.Failure("Este caso ya está tomado por otro funcionario.");
            }

            talent.AssignedStaffUserId = staffUserId;
            talent.AssignedAt = DateTime.UtcNow;
            db.ReviewAssignmentHistory.Add(CreateHistory(
                caseId,
                null,
                staffUserId,
                staffUserId,
                caseType,
                "Tomado"));
        }
        else
        {
            var company = await db.Companies.SingleOrDefaultAsync(
                item => item.Id == caseId &&
                        item.DeletedAt == null &&
                        item.MunicipalityStatus != CompanyValidationStatus.Validated,
                cancellationToken);
            if (company is null)
            {
                return ReviewAssignmentResult.Failure("El caso de empresa ya no está pendiente.");
            }

            if (company.AssignedStaffUserId.HasValue)
            {
                return company.AssignedStaffUserId == staffUserId
                    ? ReviewAssignmentResult.Success
                    : ReviewAssignmentResult.Failure("Este caso ya está tomado por otro funcionario.");
            }

            company.AssignedStaffUserId = staffUserId;
            company.AssignedAt = DateTime.UtcNow;
            db.ReviewAssignmentHistory.Add(CreateHistory(
                null,
                caseId,
                staffUserId,
                staffUserId,
                caseType,
                "Tomado"));
        }

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return ReviewAssignmentResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return ReviewAssignmentResult.Failure("Otro funcionario tomó este caso primero. Actualiza la bandeja.");
        }
    }

    private async Task<ReviewAssignmentResult> ReleaseAsync(
        Guid caseId,
        Guid actorUserId,
        string caseType,
        CancellationToken cancellationToken)
    {
        var isAdmin = await db.Users.AnyAsync(
            user => user.Id == actorUserId &&
                    user.RoleId == 1 &&
                    user.DeletedAt == null &&
                    (user.StaffProfile == null || user.StaffProfile.Active),
            cancellationToken);

        if (caseType == "Talento")
        {
            var talent = await db.Users.SingleOrDefaultAsync(
                user => user.Id == caseId &&
                        user.RoleId == 2 &&
                        user.ValidationStatus == "Pendiente" &&
                        user.DeletedAt == null,
                cancellationToken);
            if (talent is null)
            {
                return ReviewAssignmentResult.Failure("El caso de talento ya no está pendiente.");
            }

            if (talent.AssignedStaffUserId is not Guid assignedStaffUserId)
            {
                return ReviewAssignmentResult.Failure("Este caso ya está disponible en la bandeja.");
            }

            if (assignedStaffUserId != actorUserId && !isAdmin)
            {
                return ReviewAssignmentResult.Failure("Solo quien tomó el caso o un Administrador puede liberarlo.");
            }

            talent.AssignedStaffUserId = null;
            talent.AssignedAt = null;
            db.ReviewAssignmentHistory.Add(CreateHistory(
                caseId,
                null,
                assignedStaffUserId,
                actorUserId,
                caseType,
                "Liberado"));
        }
        else
        {
            var company = await db.Companies.SingleOrDefaultAsync(
                item => item.Id == caseId &&
                        item.DeletedAt == null &&
                        item.MunicipalityStatus != CompanyValidationStatus.Validated,
                cancellationToken);
            if (company is null)
            {
                return ReviewAssignmentResult.Failure("El caso de empresa ya no está pendiente.");
            }

            if (company.AssignedStaffUserId is not Guid assignedStaffUserId)
            {
                return ReviewAssignmentResult.Failure("Este caso ya está disponible en la bandeja.");
            }

            if (assignedStaffUserId != actorUserId && !isAdmin)
            {
                return ReviewAssignmentResult.Failure("Solo quien tomó el caso o un Administrador puede liberarlo.");
            }

            company.AssignedStaffUserId = null;
            company.AssignedAt = null;
            db.ReviewAssignmentHistory.Add(CreateHistory(
                null,
                caseId,
                assignedStaffUserId,
                actorUserId,
                caseType,
                "Liberado"));
        }

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return ReviewAssignmentResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return ReviewAssignmentResult.Failure("El caso cambió mientras intentabas liberarlo. Actualiza la página.");
        }
    }

    private static ReviewAssignmentHistory CreateHistory(
        Guid? talentUserId,
        Guid? companyId,
        Guid assignedStaffUserId,
        Guid actorUserId,
        string caseType,
        string action) =>
        new()
        {
            Id = Guid.NewGuid(),
            CaseType = caseType,
            TalentUserId = talentUserId,
            CompanyId = companyId,
            AssignedStaffUserId = assignedStaffUserId,
            ActorUserId = actorUserId,
            Action = action,
            CreatedAt = DateTime.UtcNow
        };
}

public sealed record ReviewAssignmentResult(bool Succeeded, string? Error)
{
    public static ReviewAssignmentResult Success { get; } = new(true, null);

    public static ReviewAssignmentResult Failure(string error) => new(false, error);
}
