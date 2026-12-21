using Microsoft.EntityFrameworkCore;
using BC = BCrypt.Net.BCrypt;
using ProviEmplea.Web.Contracts.Admin;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Data.Entities;

namespace ProviEmplea.Web.Services;

public sealed class AdminUserService(
    ProviEmpleaDbContext db,
    TalentProfileService talentProfileService)
{
    public async Task<bool> CreateAdminAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(user => user.Email == normalizedEmail, cancellationToken))
        {
            return false;
        }

        db.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            RoleId = 1,
            Email = normalizedEmail,
            PasswordHash = BC.HashPassword(password, workFactor: 10),
            ValidationStatus = "Aprobado"
        });
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<(IReadOnlyList<AdminUserSummary> Users, int Total)> GetUsersAsync(
        string? role,
        string? validationStatus,
        int page,
        int limit,
        CancellationToken cancellationToken)
    {
        var query = db.Users
            .AsNoTracking()
            .Where(user => user.DeletedAt == null)
            .Join(db.Roles, user => user.RoleId, dbRole => dbRole.Id, (user, dbRole) => new { user, dbRole });

        if (!string.IsNullOrWhiteSpace(role))
        {
            var normalizedRole = role.Trim().ToLowerInvariant();
            query = normalizedRole == "funcionario"
                ? query.Where(item => item.dbRole.Name == "admin" || item.dbRole.Name == "asesor")
                : query.Where(item => item.dbRole.Name == normalizedRole);
        }

        if (!string.IsNullOrWhiteSpace(validationStatus))
        {
            var normalizedStatus = validationStatus.Trim();
            query = query.Where(item => item.user.ValidationStatus == normalizedStatus);
        }

        var total = await query.CountAsync(cancellationToken);
        var users = await query
            .OrderByDescending(item => item.user.CreatedAt)
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(item => new AdminUserSummary(
                item.user.Id,
                item.user.Email,
                item.user.ValidationStatus,
                item.user.CreatedAt,
                item.dbRole.Name))
            .ToListAsync(cancellationToken);

        return (users, total);
    }

    public async Task<IReadOnlyList<AdminStaffSummary>> GetStaffAsync(
        CancellationToken cancellationToken)
    {
        var staff = await db.Users
            .AsNoTracking()
            .Where(user => user.DeletedAt == null &&
                           (user.Role.Name == "admin" || user.Role.Name == "asesor"))
            .OrderBy(user => user.Role.Name)
            .ThenBy(user => user.Email)
            .Select(user => new
            {
                user.Id,
                user.Email,
                RoleName = user.Role.Name,
                IsInactive = user.StaffProfile != null && !user.StaffProfile.Active,
                user.ValidationStatus,
                user.CreatedAt,
                Rut = user.StaffProfile == null ? null : user.StaffProfile.Rut,
                FirstNames = user.StaffProfile == null ? null : user.StaffProfile.Nombres,
                LastNames = user.StaffProfile == null ? null : user.StaffProfile.Apellidos
            })
            .ToListAsync(cancellationToken);

        return staff.Select(user => new AdminStaffSummary(
            user.Id,
            user.Email,
            user.RoleName,
            user.IsInactive ? "Inactivo" : user.ValidationStatus,
            user.CreatedAt,
            user.Rut,
            string.Join(" ", new[] { user.FirstNames, user.LastNames }
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name!.Trim())))).ToList();
    }

    public async Task<IReadOnlyList<AdminTalentDirectoryItem>> GetTalentDirectoryAsync(CancellationToken cancellationToken)
    {
        return await db.Users.AsNoTracking()
            .Where(user => user.RoleId == 2 && user.DeletedAt == null)
            .OrderByDescending(user => user.CreatedAt)
            .Select(user => new AdminTalentDirectoryItem(
                user.Id,
                user.Email,
                user.ValidationStatus,
                user.CreatedAt,
                user.TalentProfile == null ? null : user.TalentProfile.FullName,
                user.TalentProfile != null && user.TalentProfile.Identity != null && user.TalentProfile.Identity.Hired))
            .ToListAsync(cancellationToken);
    }

    public async Task<(bool Updated, string? Error)> SetTalentHiredAsync(
        Guid userId,
        bool hired,
        CancellationToken cancellationToken)
    {
        var identity = await db.TalentIdentities.SingleOrDefaultAsync(
            item => item.TalentProfile.UserId == userId &&
                    item.TalentProfile.DeletedAt == null &&
                    item.TalentProfile.User.DeletedAt == null &&
                    item.TalentProfile.User.RoleId == 2,
            cancellationToken);
        if (identity is null) return (false, "No se encontró el perfil de talento.");
        identity.Hired = hired;
        identity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<bool> UpdateValidationStatusAsync(
        Guid userId,
        string status,
        Guid reviewerUserId,
        CancellationToken cancellationToken)
    {
        var user = await db.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == userId && candidate.DeletedAt == null,
            cancellationToken);
        if (user is null)
        {
            return false;
        }

        if (user.RoleId == 2 &&
            status == "Aprobado" &&
            !await talentProfileService.CanApproveAsync(userId, cancellationToken))
        {
            throw new TalentApprovalPrerequisiteException(
                "No se puede aprobar el talento hasta que complete sus datos y cargue el certificado de residencia.");
        }

        if (user.RoleId == 2 &&
            user.ValidationStatus == "Pendiente" &&
            status != "Pendiente")
        {
            if (user.AssignedStaffUserId != reviewerUserId)
            {
                throw new TalentReviewAssignmentException(
                    "Debes tener tomado este caso para registrar una decisión.");
            }

            db.ReviewAssignmentHistory.Add(new ReviewAssignmentHistory
            {
                Id = Guid.NewGuid(),
                CaseType = "Talento",
                TalentUserId = userId,
                AssignedStaffUserId = reviewerUserId,
                ActorUserId = reviewerUserId,
                Action = "Cerrado",
                CreatedAt = DateTime.UtcNow
            });
            user.AssignedStaffUserId = null;
            user.AssignedAt = null;
        }

        user.ValidationStatus = status;
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new TalentReviewAssignmentException(
                "El caso cambió mientras intentabas registrar la decisión. Actualiza la página.");
        }

        return true;
    }
}

public sealed record AdminTalentDirectoryItem(
    Guid UserId,
    string Email,
    string ValidationStatus,
    DateTime CreatedAt,
    string? FullName,
    bool Hired);

public sealed class TalentApprovalPrerequisiteException(string message) : Exception(message)
{
}

public sealed class TalentReviewAssignmentException(string message) : Exception(message)
{
}
