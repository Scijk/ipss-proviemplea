using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using ProviEmplea.Web.Contracts.Talent;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Data.Entities;

namespace ProviEmplea.Web.Services;

public sealed class TalentQualificationsService(ProviEmpleaDbContext db)
{
    private const int MaxCustomItems = 10;

    // 2 a 100 caracteres; letras, números y signos comunes de herramientas (C#, .NET, Office 365).
    private static readonly Regex CompetencyNamePattern = new(
        @"^[\p{L}\p{N}][\p{L}\p{N}\p{M} .'+#&/()\-]{1,99}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex LanguageNamePattern = new(
        @"^\p{L}[\p{L}\p{M} .'\-]{1,99}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);
    public static readonly string[] EducationLevels =
    [
        "Educación Básica",
        "Educación Media",
        "Técnico Superior",
        "Universitaria Incompleta",
        "Universitaria Completa",
        "Postgrado",
        "Magíster",
        "Doctorado"
    ];

    public static readonly string[] LanguageLevels = ["Básico", "Intermedio", "Avanzado", "Nativo"];

    public static readonly IReadOnlyDictionary<string, string> WorkSchedules =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["completa"] = "Jornada completa",
            ["parcial"] = "Media jornada",
            ["por_horas"] = "Por turnos",
            ["cualquiera"] = "Sin preferencia"
        };

    public static readonly IReadOnlyDictionary<string, string> WorkModalities =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["presencial"] = "Presencial",
            ["remoto"] = "Teletrabajo",
            ["hibrido"] = "Híbrido",
            ["cualquiera"] = "Sin preferencia"
        };

    public async Task<IReadOnlyList<TalentEducationResponse>> GetEducationAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        await db.TalentEducations
            .AsNoTracking()
            .Where(item => item.TalentProfile.UserId == userId &&
                           item.TalentProfile.DeletedAt == null &&
                           item.DeletedAt == null)
            .OrderByDescending(item => item.CompletionDate)
            .Select(item => new TalentEducationResponse(
                item.Id,
                item.EducationLevel,
                item.Career,
                item.Institution,
                item.CompletionDate))
            .ToListAsync(cancellationToken);

    public async Task<(TalentEducationResponse? Education, string? Error)> SaveEducationAsync(
        Guid userId,
        Guid? educationId,
        SaveTalentEducationRequest request,
        CancellationToken cancellationToken)
    {
        if (!EducationLevels.Contains(request.EducationLevel, StringComparer.Ordinal))
        {
            return (null, "Selecciona un nivel educacional válido.");
        }

        TalentEducation? education = null;
        if (educationId.HasValue)
        {
            education = await db.TalentEducations.SingleOrDefaultAsync(
                item => item.Id == educationId.Value &&
                        item.TalentProfile.UserId == userId &&
                        item.TalentProfile.DeletedAt == null &&
                        item.DeletedAt == null,
                cancellationToken);
            if (education is null)
            {
                return (null, "Antecedente educacional no encontrado.");
            }
        }
        else
        {
            var profileId = await GetProfileIdAsync(userId, cancellationToken);
            if (profileId is null)
            {
                return (null, "Completa primero los datos básicos de tu perfil.");
            }

            education = new TalentEducation
            {
                Id = Guid.NewGuid(),
                TalentProfileId = profileId.Value,
                CreatedAt = DateTime.UtcNow
            };
            db.TalentEducations.Add(education);
        }

        education.EducationLevel = request.EducationLevel;
        education.Career = Normalize(request.Career);
        education.Institution = Normalize(request.Institution);
        education.CompletionDate = request.CompletionDate?.Date;
        education.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return (new TalentEducationResponse(
            education.Id,
            education.EducationLevel,
            education.Career,
            education.Institution,
            education.CompletionDate), null);
    }

    public async Task<bool> DeleteEducationAsync(
        Guid userId,
        Guid educationId,
        CancellationToken cancellationToken)
    {
        var education = await db.TalentEducations.SingleOrDefaultAsync(
            item => item.Id == educationId &&
                    item.TalentProfile.UserId == userId &&
                    item.TalentProfile.DeletedAt == null &&
                    item.DeletedAt == null,
            cancellationToken);
        if (education is null)
        {
            return false;
        }

        education.DeletedAt = DateTime.UtcNow;
        education.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<TalentTrainingResponse>> GetTrainingAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        await db.TalentTrainings
            .AsNoTracking()
            .Where(item => item.TalentProfile.UserId == userId &&
                           item.TalentProfile.DeletedAt == null &&
                           item.DeletedAt == null)
            .OrderByDescending(item => item.CertificationYear)
            .ThenBy(item => item.CourseName)
            .Select(item => new TalentTrainingResponse(
                item.Id,
                item.CourseName,
                item.Institution,
                item.CertificationYear))
            .ToListAsync(cancellationToken);

    public async Task<(TalentTrainingResponse? Training, string? Error)> SaveTrainingAsync(
        Guid userId,
        Guid? trainingId,
        SaveTalentTrainingRequest request,
        CancellationToken cancellationToken)
    {
        TalentTraining? training = null;
        if (trainingId.HasValue)
        {
            training = await db.TalentTrainings.SingleOrDefaultAsync(
                item => item.Id == trainingId.Value &&
                        item.TalentProfile.UserId == userId &&
                        item.TalentProfile.DeletedAt == null &&
                        item.DeletedAt == null,
                cancellationToken);
            if (training is null)
            {
                return (null, "Antecedente de perfeccionamiento no encontrado.");
            }
        }
        else
        {
            var profileId = await GetProfileIdAsync(userId, cancellationToken);
            if (profileId is null)
            {
                return (null, "Completa primero los datos básicos de tu perfil.");
            }

            training = new TalentTraining
            {
                Id = Guid.NewGuid(),
                TalentProfileId = profileId.Value,
                CreatedAt = DateTime.UtcNow
            };
            db.TalentTrainings.Add(training);
        }

        training.CourseName = request.CourseName.Trim();
        training.Institution = Normalize(request.Institution);
        training.CertificationYear = request.CertificationYear;
        training.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return (new TalentTrainingResponse(
            training.Id,
            training.CourseName,
            training.Institution,
            training.CertificationYear), null);
    }

    public async Task<bool> DeleteTrainingAsync(
        Guid userId,
        Guid trainingId,
        CancellationToken cancellationToken)
    {
        var training = await db.TalentTrainings.SingleOrDefaultAsync(
            item => item.Id == trainingId &&
                    item.TalentProfile.UserId == userId &&
                    item.TalentProfile.DeletedAt == null &&
                    item.DeletedAt == null,
            cancellationToken);
        if (training is null)
        {
            return false;
        }

        training.DeletedAt = DateTime.UtcNow;
        training.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<TalentCompetencyResponse>> GetCompetencyCatalogAsync(
        CancellationToken cancellationToken) =>
        await db.TechnicalCompetencies
            .AsNoTracking()
            .OrderBy(item => item.Name)
            .Select(item => new TalentCompetencyResponse(item.Id, item.Name))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<int>> GetTalentCompetencyIdsAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        await db.TalentCompetencies
            .AsNoTracking()
            .Where(item => item.TalentProfile.UserId == userId &&
                           item.TalentProfile.DeletedAt == null)
            .Select(item => item.CompetencyId)
            .ToListAsync(cancellationToken);

    public async Task<string?> SaveCompetenciesAsync(
        Guid userId,
        IReadOnlyCollection<int> competencyIds,
        CancellationToken cancellationToken,
        string? otherCompetencies = null)
    {
        var profileId = await GetProfileIdAsync(userId, cancellationToken);
        if (profileId is null)
        {
            return "Completa primero los datos básicos de tu perfil.";
        }

        var (otherNames, otherError) = ParseCustomNames(
            otherCompetencies,
            CompetencyNamePattern,
            "competencia");
        if (otherError is not null)
        {
            return otherError;
        }

        var distinctIds = competencyIds.Distinct().ToArray();
        var validCount = await db.TechnicalCompetencies.CountAsync(
            item => distinctIds.Contains(item.Id),
            cancellationToken);
        if (validCount != distinctIds.Length)
        {
            return "La selección contiene una competencia no disponible.";
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var finalIds = distinctIds.ToList();
        foreach (var name in otherNames)
        {
            var competencyId = await GetOrCreateCompetencyAsync(name, cancellationToken);
            if (!finalIds.Contains(competencyId))
            {
                finalIds.Add(competencyId);
            }
        }

        var existing = await db.TalentCompetencies
            .Where(item => item.TalentProfileId == profileId.Value)
            .ToListAsync(cancellationToken);
        db.TalentCompetencies.RemoveRange(existing);
        db.TalentCompetencies.AddRange(finalIds.Select(id => new TalentCompetency
        {
            TalentProfileId = profileId.Value,
            CompetencyId = id
        }));
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return null;
    }

    private async Task<int> GetOrCreateCompetencyAsync(string name, CancellationToken cancellationToken)
    {
        var key = name.ToUpperInvariant();
        var existing = await db.TechnicalCompetencies
            .FirstOrDefaultAsync(item => item.Name.ToUpper() == key, cancellationToken);
        if (existing is not null)
        {
            return existing.Id;
        }

        var nextId = (await db.TechnicalCompetencies.MaxAsync(item => (int?)item.Id, cancellationToken) ?? 0) + 1;
        var created = new TechnicalCompetency { Id = nextId, Name = name };
        db.TechnicalCompetencies.Add(created);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return created.Id;
        }
        catch (DbUpdateException)
        {
            // Otra solicitud creó la misma competencia (o el mismo ID) al mismo tiempo.
            db.Entry(created).State = EntityState.Detached;
            existing = await db.TechnicalCompetencies
                .FirstOrDefaultAsync(item => item.Name.ToUpper() == key, cancellationToken);
            if (existing is null)
            {
                throw;
            }

            return existing.Id;
        }
    }

    private async Task<int> GetOrCreateLanguageAsync(string name, CancellationToken cancellationToken)
    {
        var key = name.ToUpperInvariant();
        var existing = await db.Languages
            .FirstOrDefaultAsync(item => item.Name.ToUpper() == key, cancellationToken);
        if (existing is not null)
        {
            return existing.Id;
        }

        var nextId = (await db.Languages.MaxAsync(item => (int?)item.Id, cancellationToken) ?? 0) + 1;
        var created = new Language { Id = nextId, Name = name };
        db.Languages.Add(created);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return created.Id;
        }
        catch (DbUpdateException)
        {
            db.Entry(created).State = EntityState.Detached;
            existing = await db.Languages
                .FirstOrDefaultAsync(item => item.Name.ToUpper() == key, cancellationToken);
            if (existing is null)
            {
                throw;
            }

            return existing.Id;
        }
    }

    private static (List<string> Names, string? Error) ParseCustomNames(
        string? raw,
        Regex pattern,
        string label)
    {
        var names = new List<string>();
        if (string.IsNullOrWhiteSpace(raw))
        {
            return (names, null);
        }

        foreach (var part in Regex.Split(raw, @"[,;\r\n]+"))
        {
            var name = Regex.Replace(part, @"\s+", " ").Trim();
            if (name.Length == 0 || names.Contains(name, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!pattern.IsMatch(name))
            {
                return (names, $"El nombre de la {label} «{name}» no es válido. Usa entre 2 y 100 caracteres, sin símbolos especiales.");
            }

            names.Add(name);
        }

        return names.Count > MaxCustomItems
            ? (names, $"Puedes agregar hasta {MaxCustomItems} {label}s nuevas a la vez.")
            : (names, null);
    }

    public async Task<IReadOnlyList<TalentLanguageResponse>> GetLanguageCatalogAsync(
        CancellationToken cancellationToken) =>
        await db.Languages
            .AsNoTracking()
            .OrderBy(item => item.Name)
            .Select(item => new TalentLanguageResponse(item.Id, item.Name, null))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TalentLanguageResponse>> GetTalentLanguagesAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        await db.TalentLanguages
            .AsNoTracking()
            .Where(item => item.TalentProfile.UserId == userId &&
                           item.TalentProfile.DeletedAt == null)
            .OrderBy(item => item.Language.Name)
            .Select(item => new TalentLanguageResponse(
                item.LanguageId,
                item.Language.Name,
                item.ProficiencyLevel))
            .ToListAsync(cancellationToken);

    public async Task<string?> SaveLanguagesAsync(
        Guid userId,
        IReadOnlyCollection<TalentLanguageSelection> languages,
        CancellationToken cancellationToken,
        string? otherLanguage = null,
        string? otherLanguageLevel = null)
    {
        var profileId = await GetProfileIdAsync(userId, cancellationToken);
        if (profileId is null)
        {
            return "Completa primero los datos básicos de tu perfil.";
        }

        var selected = languages
            .Where(item => !string.IsNullOrWhiteSpace(item.ProficiencyLevel))
            .GroupBy(item => item.LanguageId)
            .Select(group => group.Last())
            .ToArray();
        if (selected.Any(item => !LanguageLevels.Contains(item.ProficiencyLevel, StringComparer.Ordinal)))
        {
            return "Selecciona un nivel de dominio válido para cada idioma.";
        }

        var (otherNames, otherError) = ParseCustomNames(otherLanguage, LanguageNamePattern, "idioma");
        if (otherError is not null)
        {
            return otherError;
        }

        if (otherNames.Count > 1)
        {
            return "Agrega un idioma nuevo a la vez.";
        }

        if (otherNames.Count == 1 &&
            (string.IsNullOrWhiteSpace(otherLanguageLevel) ||
             !LanguageLevels.Contains(otherLanguageLevel, StringComparer.Ordinal)))
        {
            return "Selecciona el nivel de dominio del idioma que agregaste.";
        }

        var selectedIds = selected.Select(item => item.LanguageId).ToArray();
        var validCount = await db.Languages.CountAsync(
            item => selectedIds.Contains(item.Id),
            cancellationToken);
        if (validCount != selectedIds.Length)
        {
            return "La selección contiene un idioma no disponible.";
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var finalLevels = selected.ToDictionary(item => item.LanguageId, item => item.ProficiencyLevel);
        if (otherNames.Count == 1)
        {
            var languageId = await GetOrCreateLanguageAsync(otherNames[0], cancellationToken);
            finalLevels[languageId] = otherLanguageLevel!;
        }

        var existing = await db.TalentLanguages
            .Where(item => item.TalentProfileId == profileId.Value)
            .ToListAsync(cancellationToken);
        db.TalentLanguages.RemoveRange(existing);
        db.TalentLanguages.AddRange(finalLevels.Select(item => new TalentLanguage
        {
            TalentProfileId = profileId.Value,
            LanguageId = item.Key,
            ProficiencyLevel = item.Value
        }));
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return null;
    }

    public async Task<TalentPreferencesResponse?> GetPreferencesAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        await db.TalentProfiles
            .AsNoTracking()
            .Where(item => item.UserId == userId && item.DeletedAt == null)
            .Select(item => new TalentPreferencesResponse(item.DesiredWorkSchedule, item.DesiredWorkModality))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<string?> SavePreferencesAsync(
        Guid userId,
        SaveTalentPreferencesRequest request,
        CancellationToken cancellationToken)
    {
        if (!IsValidChoice(request.DesiredWorkSchedule, WorkSchedules) ||
            !IsValidChoice(request.DesiredWorkModality, WorkModalities))
        {
            return "Selecciona una jornada y modalidad válidas.";
        }

        var profile = await db.TalentProfiles.SingleOrDefaultAsync(
            item => item.UserId == userId && item.DeletedAt == null,
            cancellationToken);
        if (profile is null)
        {
            return "Completa primero los datos básicos de tu perfil.";
        }

        profile.DesiredWorkSchedule = Normalize(request.DesiredWorkSchedule);
        profile.DesiredWorkModality = Normalize(request.DesiredWorkModality);
        await db.SaveChangesAsync(cancellationToken);
        return null;
    }

    private Task<Guid?> GetProfileIdAsync(Guid userId, CancellationToken cancellationToken) =>
        db.TalentProfiles
            .Where(item => item.UserId == userId && item.DeletedAt == null)
            .Select(item => (Guid?)item.Id)
            .SingleOrDefaultAsync(cancellationToken);

    private static bool IsValidChoice(string? value, IReadOnlyDictionary<string, string> choices) =>
        string.IsNullOrWhiteSpace(value) || choices.ContainsKey(value);

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
