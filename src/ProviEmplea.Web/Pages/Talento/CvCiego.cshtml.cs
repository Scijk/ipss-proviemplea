using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Talent;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Talento;

[Authorize(Roles = "talento")]
public sealed class CvCiegoModel(
    TalentProfileService profileService,
    TalentQualificationsService qualificationsService) : PageModel
{
    public TalentProfileResponse? Profile { get; private set; }
    public IReadOnlyList<WorkExperienceResponse> Experiences { get; private set; } = [];
    public IReadOnlyList<TalentEducationResponse> Educations { get; private set; } = [];
    public IReadOnlyList<TalentTrainingResponse> Trainings { get; private set; } = [];
    public IReadOnlyList<TalentCompetencyResponse> Competencies { get; private set; } = [];
    public IReadOnlyList<TalentLanguageResponse> Languages { get; private set; } = [];
    public string DesiredScheduleLabel => GetLabel(Profile?.DesiredWorkSchedule, TalentQualificationsService.WorkSchedules);
    public string DesiredModalityLabel => GetLabel(Profile?.DesiredWorkModality, TalentQualificationsService.WorkModalities);

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Profile = await profileService.GetProfileAsync(CurrentUserId, cancellationToken);
        Experiences = await profileService.GetWorkExperiencesAsync(CurrentUserId, cancellationToken);
        Educations = await qualificationsService.GetEducationAsync(CurrentUserId, cancellationToken);
        Trainings = await qualificationsService.GetTrainingAsync(CurrentUserId, cancellationToken);
        var competencyIds = await qualificationsService.GetTalentCompetencyIdsAsync(CurrentUserId, cancellationToken);
        Competencies = (await qualificationsService.GetCompetencyCatalogAsync(cancellationToken))
            .Where(item => competencyIds.Contains(item.Id))
            .ToList();
        Languages = await qualificationsService.GetTalentLanguagesAsync(CurrentUserId, cancellationToken);
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static string GetLabel(string? value, IReadOnlyDictionary<string, string> labels) =>
        value is not null && labels.TryGetValue(value, out var label) ? label : "No especificada";
}



