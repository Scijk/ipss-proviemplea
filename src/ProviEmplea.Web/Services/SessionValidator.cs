using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Data.Entities;

namespace ProviEmplea.Web.Services;

/// <summary>
/// Verifica que un JWT siga vigente frente a la base de datos. El token conserva el rol y el
/// estado del momento del login; esta validación evita que un usuario eliminado, con rol cambiado
/// o con empresa dada de baja siga operando hasta que expire el token.
/// </summary>
public static class SessionValidator
{
    private const int CompanyRoleId = 3;

    public static async Task<bool> IsSessionCurrentAsync(
        ProviEmpleaDbContext db,
        ClaimsPrincipal? principal,
        CancellationToken cancellationToken)
    {
        if (principal is null ||
            !Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ||
            !int.TryParse(principal.FindFirstValue("id_rol"), out var tokenRoleId))
        {
            return false;
        }

        var currentRoleId = await db.Users
            .AsNoTracking()
            .Where(user => user.Id == userId && user.DeletedAt == null)
            .Select(user => (int?)user.RoleId)
            .SingleOrDefaultAsync(cancellationToken);

        if (currentRoleId != tokenRoleId)
        {
            return false;
        }

        if (tokenRoleId != CompanyRoleId)
        {
            return true;
        }

        // Misma regla que el login: la empresa del usuario debe seguir validada.
        return await db.CompanyUsers
            .AsNoTracking()
            .AnyAsync(membership =>
                    membership.UserId == userId &&
                    membership.Company.DeletedAt == null &&
                    membership.Company.MunicipalityStatus == CompanyValidationStatus.Validated,
                cancellationToken);
    }
}

