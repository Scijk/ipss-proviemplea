namespace ProviEmplea.Web.Data.Entities;

public sealed class TalentProfile
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string? Summary { get; set; }
    public string? DesiredWorkSchedule { get; set; }
    public string? DesiredWorkModality { get; set; }
    public bool DisabilityProgramOptIn { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public User User { get; set; } = null!;
    public TalentIdentity? Identity { get; set; }
    public ICollection<WorkExperience> WorkExperiences { get; } = new List<WorkExperience>();
    public ICollection<TalentDocument> Documents { get; } = new List<TalentDocument>();
    public ICollection<TalentEducation> Educations { get; } = new List<TalentEducation>();
    public ICollection<TalentTraining> Trainings { get; } = new List<TalentTraining>();
    public ICollection<TalentCompetency> Competencies { get; } = new List<TalentCompetency>();
    public ICollection<TalentLanguage> Languages { get; } = new List<TalentLanguage>();
    public ICollection<RecruitmentRequest> RecruitmentRequests { get; } = new List<RecruitmentRequest>();
}
