using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ProviEmplea.Web.Data.Entities;

namespace ProviEmplea.Web.Data;

public sealed class ProviEmpleaDbContext(DbContextOptions<ProviEmpleaDbContext> options)
    : DbContext(options)
{
    private static readonly ValueConverter<Guid, string> GuidStringConverter = new(
        value => value.ToString("D"),
        value => Guid.Parse(value));

    private static readonly ValueConverter<bool, int> BoolIntConverter = new(
        value => value ? 1 : 0,
        value => value != 0);

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Funcionario> StaffProfiles => Set<Funcionario>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CompanyUser> CompanyUsers => Set<CompanyUser>();
    public DbSet<Commune> Communes => Set<Commune>();
    public DbSet<CompanyValidationHistory> CompanyValidationHistory => Set<CompanyValidationHistory>();
    public DbSet<ReviewAssignmentHistory> ReviewAssignmentHistory => Set<ReviewAssignmentHistory>();
    public DbSet<Industry> Industries => Set<Industry>();
    public DbSet<CompanyType> CompanyTypes => Set<CompanyType>();
    public DbSet<TalentProfile> TalentProfiles => Set<TalentProfile>();
    public DbSet<WorkExperience> WorkExperiences => Set<WorkExperience>();
    public DbSet<TalentDocument> TalentDocuments => Set<TalentDocument>();
    public DbSet<TalentEducation> TalentEducations => Set<TalentEducation>();
    public DbSet<TalentTraining> TalentTrainings => Set<TalentTraining>();
    public DbSet<TechnicalCompetency> TechnicalCompetencies => Set<TechnicalCompetency>();
    public DbSet<TalentCompetency> TalentCompetencies => Set<TalentCompetency>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<TalentLanguage> TalentLanguages => Set<TalentLanguage>();
    public DbSet<RecruitmentStatus> RecruitmentStatuses => Set<RecruitmentStatus>();
    public DbSet<RecruitmentRequest> RecruitmentRequests => Set<RecruitmentRequest>();
    public DbSet<RecruitmentRequestHistory> RecruitmentRequestHistories => Set<RecruitmentRequestHistory>();
    public DbSet<TalentIdentity> TalentIdentities => Set<TalentIdentity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("ROLES");
            entity.HasKey(role => role.Id);
            entity.Property(role => role.Id).HasColumnName("ID_ROL").ValueGeneratedNever();
            entity.Property(role => role.Name).HasColumnName("NOMBRE").HasMaxLength(50).IsRequired();
            entity.HasIndex(role => role.Name).IsUnique();
            entity.HasData(
                new Role { Id = 1, Name = "admin" },
                new Role { Id = 2, Name = "talento" },
                new Role { Id = 3, Name = "empresa" },
                new Role { Id = 4, Name = "asesor" });
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("USUARIOS");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Id)
                .HasColumnName("ID_USUARIO")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(user => user.RoleId).HasColumnName("ID_ROL");
            entity.Property(user => user.Email).HasColumnName("CORREO").HasMaxLength(255).IsRequired();
            entity.Property(user => user.PasswordHash).HasColumnName("PASSWORD_HASH").HasMaxLength(255).IsRequired();
            entity.Property(user => user.ValidationStatus).HasColumnName("ESTADO_VALIDACION").HasMaxLength(50).IsRequired();
            entity.Property(user => user.AssignedStaffUserId).HasColumnName("ID_FUNCIONARIO_ASIGNADO")
                .HasConversion(new ValueConverter<Guid?, string?>(
                    value => value.HasValue ? value.Value.ToString("D") : null,
                    value => value == null ? null : Guid.Parse(value)))
                .HasColumnType("VARCHAR2(36 CHAR)").IsConcurrencyToken();
            entity.Property(user => user.AssignedAt).HasColumnName("FECHA_ASIGNACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(user => user.FailedLoginAttempts).HasColumnName("INTENTOS_FALLIDOS").HasColumnType("NUMBER(3)");
            entity.Property(user => user.LockedUntil).HasColumnName("BLOQUEADO_HASTA").HasColumnType("TIMESTAMP(6)");
            entity.Property(user => user.CreatedAt).HasColumnName("FECHA_CREACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(user => user.UpdatedAt).HasColumnName("FECHA_ACTUALIZACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(user => user.DeletedAt).HasColumnName("FECHA_ELIMINACION").HasColumnType("TIMESTAMP(6)");
            entity.HasIndex(user => user.Email).IsUnique();
            entity.HasOne(user => user.Role)
                .WithMany(role => role.Users)
                .HasForeignKey(user => user.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(user => user.AssignedStaffUser)
                .WithMany()
                .HasForeignKey(user => user.AssignedStaffUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Funcionario>(entity =>
        {
            entity.ToTable("FUNCIONARIOS");
            entity.HasKey(staff => staff.UserId);
            entity.Property(staff => staff.UserId)
                .HasColumnName("ID_USUARIO")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(staff => staff.Rut).HasColumnName("RUT").HasMaxLength(12).IsRequired();
            entity.Property(staff => staff.Nombres).HasColumnName("NOMBRES").HasMaxLength(100);
            entity.Property(staff => staff.Apellidos).HasColumnName("APELLIDOS").HasMaxLength(100);
            entity.Property(staff => staff.Active).HasColumnName("ACTIVO").HasConversion(BoolIntConverter).HasColumnType("NUMBER(1)");
            entity.HasIndex(staff => staff.Rut).IsUnique();
            entity.HasOne(staff => staff.User)
                .WithOne(user => user.StaffProfile)
                .HasForeignKey<Funcionario>(staff => staff.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Industry>(entity =>
        {
            entity.ToTable("RUBROS_EMPRESA");
            entity.HasKey(industry => industry.Id);
            entity.Property(industry => industry.Id).HasColumnName("ID_RUBRO").ValueGeneratedNever();
            entity.Property(industry => industry.Name).HasColumnName("NOMBRE").HasMaxLength(100).IsRequired();
            entity.HasIndex(industry => industry.Name).IsUnique();
            entity.HasData(
                new Industry { Id = 1, Name = "Tecnología" },
                new Industry { Id = 2, Name = "Salud" },
                new Industry { Id = 3, Name = "Educación" },
                new Industry { Id = 4, Name = "Comercio" },
                new Industry { Id = 5, Name = "Construcción" },
                new Industry { Id = 6, Name = "Gastronomía" },
                new Industry { Id = 7, Name = "Finanzas" },
                new Industry { Id = 8, Name = "Legal" },
                new Industry { Id = 9, Name = "Marketing" },
                new Industry { Id = 10, Name = "Logística" });
        });

        modelBuilder.Entity<CompanyType>(entity =>
        {
            entity.ToTable("TIPOS_EMPRESA");
            entity.HasKey(type => type.Id);
            entity.Property(type => type.Id).HasColumnName("ID_TIPO").ValueGeneratedNever();
            entity.Property(type => type.Name).HasColumnName("NOMBRE").HasMaxLength(100).IsRequired();
            entity.HasIndex(type => type.Name).IsUnique();
            entity.HasData(
                new CompanyType { Id = 1, Name = "Contratación directa" },
                new CompanyType { Id = 2, Name = "EST" },
                new CompanyType { Id = 3, Name = "Outsourcing" });
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("EMPRESAS");
            entity.HasKey(company => company.Id);
            entity.Property(company => company.Id)
                .HasColumnName("ID_EMPRESA")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(company => company.TaxId).HasColumnName("RUT_EMPRESA").HasMaxLength(20).IsRequired();
            entity.Property(company => company.Name).HasColumnName("NOMBRE_EMPRESA").HasMaxLength(255).IsRequired();
            entity.Property(company => company.IndustryId).HasColumnName("ID_RUBRO");
            entity.Property(company => company.CompanyTypeId).HasColumnName("ID_TIPO_EMPRESA");
            entity.Property(company => company.MunicipalityStatus).HasColumnName("ESTADO_VALIDACION_MUNICIPAL").HasMaxLength(40).IsRequired();
            entity.Property(company => company.AssignedStaffUserId).HasColumnName("ID_FUNCIONARIO_ASIGNADO")
                .HasConversion(new ValueConverter<Guid?, string?>(
                    value => value.HasValue ? value.Value.ToString("D") : null,
                    value => value == null ? null : Guid.Parse(value)))
                .HasColumnType("VARCHAR2(36 CHAR)").IsConcurrencyToken();
            entity.Property(company => company.AssignedAt).HasColumnName("FECHA_ASIGNACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(company => company.Address).HasColumnName("DIRECCION").HasMaxLength(255);
            entity.Property(company => company.CommuneId).HasColumnName("ID_COMUNA");
            entity.Property(company => company.Phone).HasColumnName("TELEFONO_EMPRESA").HasMaxLength(20);
            entity.Property(company => company.Website).HasColumnName("SITIO_WEB").HasMaxLength(255);
            entity.Property(company => company.ResubmissionCount).HasColumnName("CANTIDAD_REENVIO").IsRequired();
            entity.Property(company => company.Presentation).HasColumnName("PRESENTACION").HasColumnType("CLOB");
            entity.Property(company => company.Benefits).HasColumnName("BENEFICIOS").HasColumnType("CLOB");
            entity.Property(company => company.LogoUrl).HasColumnName("LOGO_URL").HasMaxLength(255);
            entity.Property(company => company.CreatedAt).HasColumnName("FECHA_CREACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(company => company.UpdatedAt).HasColumnName("FECHA_ACTUALIZACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(company => company.DeletedAt).HasColumnName("FECHA_ELIMINACION").HasColumnType("TIMESTAMP(6)");
            entity.HasIndex(company => company.TaxId).IsUnique();
            entity.HasOne(company => company.Industry).WithMany().HasForeignKey(company => company.IndustryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(company => company.CompanyType).WithMany().HasForeignKey(company => company.CompanyTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(company => company.Commune).WithMany(commune => commune.Companies)
                .HasForeignKey(company => company.CommuneId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(company => company.AssignedStaffUser)
                .WithMany()
                .HasForeignKey(company => company.AssignedStaffUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Commune>(entity =>
        {
            entity.ToTable("COMUNAS");
            entity.HasKey(commune => commune.Id);
            entity.Property(commune => commune.Id).HasColumnName("ID_COMUNA").ValueGeneratedOnAdd();
            entity.Property(commune => commune.Name).HasColumnName("NOMBRE").HasMaxLength(100).IsRequired();
            entity.Property(commune => commune.RegionName).HasColumnName("REGION").HasMaxLength(100).IsRequired();
            entity.HasIndex(commune => new { commune.RegionName, commune.Name }).IsUnique();
        });

        modelBuilder.Entity<CompanyUser>(entity =>
        {
            entity.ToTable("USUARIOS_EMPRESA");
            entity.HasKey(membership => membership.UserId);
            entity.Property(membership => membership.UserId)
                .HasColumnName("ID_USUARIO")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(membership => membership.CompanyId)
                .HasColumnName("ID_EMPRESA")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(membership => membership.FullName).HasColumnName("NOMBRE_COMPLETO").HasMaxLength(255).IsRequired();
            entity.Property(membership => membership.FirstNames).HasColumnName("NOMBRES").HasMaxLength(100);
            entity.Property(membership => membership.LastNames).HasColumnName("APELLIDOS").HasMaxLength(100);
            entity.Property(membership => membership.Position).HasColumnName("CARGO").HasMaxLength(150);
            entity.Property(membership => membership.ContactPhone).HasColumnName("TELEFONO_CONTACTO").HasMaxLength(20);
            entity.Property(membership => membership.TermsVersion).HasColumnName("VERSION_TERMINOS").HasMaxLength(30);
            entity.Property(membership => membership.TermsAcceptedAt).HasColumnName("FECHA_ACEPTACION_TERMINOS").HasColumnType("TIMESTAMP(6)");
            entity.HasOne(membership => membership.User)
                .WithOne(user => user.CompanyMembership)
                .HasForeignKey<CompanyUser>(membership => membership.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(membership => membership.Company)
                .WithMany(company => company.Users)
                .HasForeignKey(membership => membership.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CompanyValidationHistory>(entity =>
        {
            entity.ToTable("HISTORIAL_VALIDACION_EMPRESA");
            entity.HasKey(history => history.Id);
            entity.Property(history => history.Id).HasColumnName("ID_HISTORIAL")
                .HasConversion(GuidStringConverter).HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(history => history.CompanyId).HasColumnName("ID_EMPRESA")
                .HasConversion(GuidStringConverter).HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(history => history.Status).HasColumnName("ESTADO").HasMaxLength(40).IsRequired();
            entity.Property(history => history.Reason).HasColumnName("MOTIVO").HasMaxLength(500);
            entity.Property(history => history.Comment).HasColumnName("COMENTARIO").HasColumnType("CLOB");
            entity.Property(history => history.AdminUserId).HasColumnName("ID_ADMIN")
                .HasConversion(new ValueConverter<Guid?, string?>(
                    value => value.HasValue ? value.Value.ToString("D") : null,
                    value => value == null ? null : Guid.Parse(value)))
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(history => history.CreatedAt).HasColumnName("FECHA_CREACION").HasColumnType("TIMESTAMP(6)");
            entity.HasIndex(history => new { history.CompanyId, history.CreatedAt });
            entity.HasOne(history => history.Company).WithMany(company => company.ValidationHistory)
                .HasForeignKey(history => history.CompanyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(history => history.AdminUser).WithMany()
                .HasForeignKey(history => history.AdminUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ReviewAssignmentHistory>(entity =>
        {
            entity.ToTable("HISTORIAL_ASIGNACION_REVISION");
            entity.HasKey(history => history.Id);
            entity.Property(history => history.Id).HasColumnName("ID_HISTORIAL")
                .HasConversion(GuidStringConverter).HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(history => history.CaseType).HasColumnName("TIPO_CASO").HasMaxLength(20).IsRequired();
            entity.Property(history => history.TalentUserId).HasColumnName("ID_USUARIO_TALENTO")
                .HasConversion(new ValueConverter<Guid?, string?>(
                    value => value.HasValue ? value.Value.ToString("D") : null,
                    value => value == null ? null : Guid.Parse(value)))
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(history => history.CompanyId).HasColumnName("ID_EMPRESA")
                .HasConversion(new ValueConverter<Guid?, string?>(
                    value => value.HasValue ? value.Value.ToString("D") : null,
                    value => value == null ? null : Guid.Parse(value)))
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(history => history.AssignedStaffUserId).HasColumnName("ID_FUNCIONARIO")
                .HasConversion(GuidStringConverter).HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(history => history.ActorUserId).HasColumnName("ID_ACTOR")
                .HasConversion(GuidStringConverter).HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(history => history.Action).HasColumnName("ACCION").HasMaxLength(20).IsRequired();
            entity.Property(history => history.CreatedAt).HasColumnName("FECHA_CREACION").HasColumnType("TIMESTAMP(6)");
            entity.HasIndex(history => new { history.TalentUserId, history.CreatedAt });
            entity.HasIndex(history => new { history.CompanyId, history.CreatedAt });
            entity.HasOne(history => history.TalentUser).WithMany()
                .HasForeignKey(history => history.TalentUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(history => history.Company).WithMany()
                .HasForeignKey(history => history.CompanyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(history => history.AssignedStaffUser).WithMany()
                .HasForeignKey(history => history.AssignedStaffUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(history => history.ActorUser).WithMany()
                .HasForeignKey(history => history.ActorUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TalentProfile>(entity =>
        {
            entity.ToTable("TALENTOS");
            entity.HasKey(profile => profile.Id);
            entity.Property(profile => profile.Id)
                .HasColumnName("ID_TALENTO")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(profile => profile.UserId)
                .HasColumnName("ID_USUARIO")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(profile => profile.FullName).HasColumnName("NOMBRE_COMPLETO").HasMaxLength(200).IsRequired();
            entity.Property(profile => profile.NationalId).HasColumnName("RUT").HasMaxLength(12).IsRequired();
            entity.Property(profile => profile.Phone).HasColumnName("TELEFONO").HasMaxLength(20).IsRequired();
            entity.Property(profile => profile.Summary).HasColumnName("RESUMEN").HasMaxLength(2000);
            entity.Property(profile => profile.DesiredWorkSchedule).HasColumnName("JORNADA_DESCANSO").HasMaxLength(30);
            entity.Property(profile => profile.DesiredWorkModality).HasColumnName("MODALIDAD_DESCANSO").HasMaxLength(30);
            entity.Property(profile => profile.DisabilityProgramOptIn)
                .HasColumnName("DISCAPACIDAD_LEY21015")
                .HasConversion(BoolIntConverter)
                .HasColumnType("NUMBER(1)");
            entity.Property(profile => profile.BirthDate).HasColumnName("FECHA_NACIMIENTO").HasColumnType("DATE");
            entity.Property(profile => profile.CreatedAt).HasColumnName("FECHA_CREACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(profile => profile.UpdatedAt).HasColumnName("FECHA_ACTUALIZACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(profile => profile.DeletedAt).HasColumnName("FECHA_ELIMINACION").HasColumnType("TIMESTAMP(6)");
            entity.HasIndex(profile => profile.UserId).IsUnique();
            entity.HasIndex(profile => profile.NationalId).IsUnique();
            entity.HasOne(profile => profile.User)
                .WithOne(user => user.TalentProfile)
                .HasForeignKey<TalentProfile>(profile => profile.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TalentIdentity>(entity =>
        {
            entity.ToTable("TALENTO_IDENTIDAD");
            entity.HasKey(identity => identity.TalentProfileId);
            entity.Property(identity => identity.TalentProfileId)
                .HasColumnName("ID_TALENTO")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(identity => identity.DocumentType).HasColumnName("TIPO_DOCUMENTO").HasMaxLength(30).IsRequired();
            entity.Property(identity => identity.DocumentNumber).HasColumnName("NUMERO_DOCUMENTO").HasMaxLength(20).IsRequired();
            entity.Property(identity => identity.FirstNames).HasColumnName("NOMBRES").HasMaxLength(100);
            entity.Property(identity => identity.LastNames).HasColumnName("APELLIDOS").HasMaxLength(100);
            entity.Property(identity => identity.BirthDate).HasColumnName("FECHA_NACIMIENTO").HasColumnType("DATE");
            entity.Property(identity => identity.Phone).HasColumnName("TELEFONO").HasMaxLength(20);
            entity.Property(identity => identity.Address).HasColumnName("DIRECCION").HasMaxLength(255);
            entity.Property(identity => identity.ResidenceCommune).HasColumnName("COMUNA_RESIDENCIA").HasMaxLength(100);
            entity.Property(identity => identity.Hired).HasColumnName("CONTRATADO");
            entity.Property(identity => identity.CreatedAt).HasColumnName("FECHA_CREACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(identity => identity.UpdatedAt).HasColumnName("FECHA_ACTUALIZACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(identity => identity.DeletedAt).HasColumnName("FECHA_ELIMINACION").HasColumnType("TIMESTAMP(6)");
            entity.HasIndex(identity => identity.DocumentNumber).IsUnique();
            entity.HasOne(identity => identity.TalentProfile)
                .WithOne(profile => profile.Identity)
                .HasForeignKey<TalentIdentity>(identity => identity.TalentProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkExperience>(entity =>
        {
            entity.ToTable("ANTECEDENTES_LABORALES");
            entity.HasKey(experience => experience.Id);
            entity.Property(experience => experience.Id)
                .HasColumnName("ID_LABORAL")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(experience => experience.TalentProfileId)
                .HasColumnName("ID_TALENTO")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(experience => experience.EmployerName).HasColumnName("EMPRESA").HasMaxLength(150).IsRequired();
            entity.Property(experience => experience.JobTitle).HasColumnName("CARGO").HasMaxLength(100).IsRequired();
            entity.Property(experience => experience.Description).HasColumnName("DESCRIPCION").HasColumnType("CLOB");
            entity.Property(experience => experience.StartDate).HasColumnName("FECHA_INICIO").HasColumnType("DATE");
            entity.Property(experience => experience.EndDate).HasColumnName("FECHA_FIN").HasColumnType("DATE");
            entity.Property(experience => experience.DeletedAt).HasColumnName("FECHA_ELIMINACION").HasColumnType("TIMESTAMP(6)");
            entity.HasOne(experience => experience.TalentProfile)
                .WithMany(profile => profile.WorkExperiences)
                .HasForeignKey(experience => experience.TalentProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TalentEducation>(entity =>
        {
            entity.ToTable("ANTECEDENTES_EDUCACIONALES");
            entity.HasKey(education => education.Id);
            entity.Property(education => education.Id).HasColumnName("ID_EDUCACION")
                .HasConversion(GuidStringConverter).HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(education => education.TalentProfileId).HasColumnName("ID_TALENTO")
                .HasConversion(GuidStringConverter).HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(education => education.EducationLevel).HasColumnName("NIVEL_EDUCACIONAL")
                .HasMaxLength(100).IsRequired();
            entity.Property(education => education.Career).HasColumnName("CARRERA").HasMaxLength(150);
            entity.Property(education => education.Institution).HasColumnName("INSTITUCION").HasMaxLength(150);
            entity.Property(education => education.CompletionDate).HasColumnName("FECHA_TERMINACION").HasColumnType("DATE");
            entity.Property(education => education.CreatedAt).HasColumnName("FECHA_CREACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(education => education.UpdatedAt).HasColumnName("FECHA_ACTUALIZACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(education => education.DeletedAt).HasColumnName("FECHA_ELIMINACION").HasColumnType("TIMESTAMP(6)");
            entity.HasOne(education => education.TalentProfile)
                .WithMany(profile => profile.Educations)
                .HasForeignKey(education => education.TalentProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TalentTraining>(entity =>
        {
            entity.ToTable("PERFECCIONAMIENTO");
            entity.HasKey(training => training.Id);
            entity.Property(training => training.Id).HasColumnName("ID_PERFECCIONAMIENTO")
                .HasConversion(GuidStringConverter).HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(training => training.TalentProfileId).HasColumnName("ID_TALENTO")
                .HasConversion(GuidStringConverter).HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(training => training.CourseName).HasColumnName("NOMBRE_CURSO").HasMaxLength(200).IsRequired();
            entity.Property(training => training.Institution).HasColumnName("INSTITUCION").HasMaxLength(150);
            entity.Property(training => training.CertificationYear).HasColumnName("ANIO_CERTIFICACION");
            entity.Property(training => training.CreatedAt).HasColumnName("FECHA_CREACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(training => training.UpdatedAt).HasColumnName("FECHA_ACTUALIZACION").HasColumnType("TIMESTAMP(6)");
            entity.Property(training => training.DeletedAt).HasColumnName("FECHA_ELIMINACION").HasColumnType("TIMESTAMP(6)");
            entity.HasOne(training => training.TalentProfile)
                .WithMany(profile => profile.Trainings)
                .HasForeignKey(training => training.TalentProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TechnicalCompetency>(entity =>
        {
            entity.ToTable("COMPETENCIAS_TECNICAS");
            entity.HasKey(competency => competency.Id);
            entity.Property(competency => competency.Id).HasColumnName("ID_COMPETENCIA").ValueGeneratedNever();
            entity.Property(competency => competency.Name).HasColumnName("NOMBRE").HasMaxLength(100).IsRequired();
            entity.Property(competency => competency.Category).HasColumnName("CATEGORIA").HasMaxLength(100);
            entity.HasIndex(competency => competency.Name).IsUnique();
        });

        modelBuilder.Entity<TalentCompetency>(entity =>
        {
            entity.ToTable("TALENTO_COMPETENCIA");
            entity.HasKey(item => new { item.TalentProfileId, item.CompetencyId });
            entity.Property(item => item.TalentProfileId).HasColumnName("ID_TALENTO")
                .HasConversion(GuidStringConverter).HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(item => item.CompetencyId).HasColumnName("ID_COMPETENCIA");
            entity.HasOne(item => item.TalentProfile)
                .WithMany(profile => profile.Competencies)
                .HasForeignKey(item => item.TalentProfileId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(item => item.Competency)
                .WithMany(competency => competency.TalentCompetencies)
                .HasForeignKey(item => item.CompetencyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.ToTable("IDIOMAS");
            entity.HasKey(language => language.Id);
            entity.Property(language => language.Id).HasColumnName("ID_IDIOMA").ValueGeneratedNever();
            entity.Property(language => language.Name).HasColumnName("NOMBRE").HasMaxLength(100).IsRequired();
            entity.HasIndex(language => language.Name).IsUnique();
        });

        modelBuilder.Entity<TalentLanguage>(entity =>
        {
            entity.ToTable("TALENTO_IDIOMA");
            entity.HasKey(item => new { item.TalentProfileId, item.LanguageId });
            entity.Property(item => item.TalentProfileId).HasColumnName("ID_TALENTO")
                .HasConversion(GuidStringConverter).HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(item => item.LanguageId).HasColumnName("ID_IDIOMA");
            entity.Property(item => item.ProficiencyLevel).HasColumnName("NIVEL_IDIOMA").HasMaxLength(30);
            entity.HasOne(item => item.TalentProfile)
                .WithMany(profile => profile.Languages)
                .HasForeignKey(item => item.TalentProfileId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(item => item.Language)
                .WithMany(language => language.TalentLanguages)
                .HasForeignKey(item => item.LanguageId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TalentDocument>(entity =>
        {
            entity.ToTable("ARCHIVOS_TALENTO");
            entity.HasKey(document => document.Id);
            entity.Property(document => document.Id)
                .HasColumnName("ID_ARCHIVO")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(document => document.TalentProfileId)
                .HasColumnName("ID_TALENTO")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(document => document.DocumentType).HasColumnName("TIPO_DOCUMENTO").HasMaxLength(50).IsRequired();
            entity.Property(document => document.Extension).HasColumnName("FORMATO").HasMaxLength(10).IsRequired();
            entity.Property(document => document.ContentType).HasColumnName("TIPO_CONTENIDO").HasMaxLength(100).IsRequired();
            entity.Property(document => document.StorageKey).HasColumnName("CLAVE_ALMACENAMIENTO").HasMaxLength(80).IsRequired();
            entity.Property(document => document.SizeBytes).HasColumnName("TAMANO_BYTES").IsRequired();
            entity.Property(document => document.UploadedAt).HasColumnName("FECHA_SUBIDA").HasColumnType("TIMESTAMP(6)");
            entity.Property(document => document.DeletedAt).HasColumnName("FECHA_ELIMINACION").HasColumnType("TIMESTAMP(6)");
            entity.HasIndex(document => new { document.TalentProfileId, document.DocumentType, document.UploadedAt });
            entity.HasOne(document => document.TalentProfile)
                .WithMany(profile => profile.Documents)
                .HasForeignKey(document => document.TalentProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RecruitmentStatus>(entity =>
        {
            entity.ToTable("ESTADOS_SEGUIMIENTO");
            entity.HasKey(status => status.Id);
            entity.Property(status => status.Id).HasColumnName("ID_ESTADO").ValueGeneratedNever();
            entity.Property(status => status.Name).HasColumnName("NOMBRE").HasMaxLength(50).IsRequired();
            entity.HasIndex(status => status.Name).IsUnique();
            entity.HasData(
                new RecruitmentStatus { Id = 1, Name = "Solicitado" },
                new RecruitmentStatus { Id = 2, Name = "Contactado" },
                new RecruitmentStatus { Id = 3, Name = "Entrevista" },
                new RecruitmentStatus { Id = 4, Name = "Seleccionado" },
                new RecruitmentStatus { Id = 5, Name = "No seleccionado" },
                new RecruitmentStatus { Id = 6, Name = "Cerrado" });
        });

        modelBuilder.Entity<RecruitmentRequest>(entity =>
        {
            entity.ToTable("SOLICITUDES_TALENTO");
            entity.HasKey(request => request.Id);
            entity.Property(request => request.Id)
                .HasColumnName("ID_SOLICITUD")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(request => request.CompanyId)
                .HasColumnName("ID_EMPRESA")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(request => request.TalentProfileId)
                .HasColumnName("ID_TALENTO")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(request => request.StatusId).HasColumnName("ID_ESTADO");
            entity.Property(request => request.InternalNotes).HasColumnName("NOTAS_INTERNAS").HasColumnType("CLOB");
            entity.Property(request => request.CreatedAt).HasColumnName("FECHA_SOLICITUD").HasColumnType("TIMESTAMP(6)");
            entity.Property(request => request.UpdatedAt).HasColumnName("FECHA_ACTUALIZACION").HasColumnType("TIMESTAMP(6)");
            entity.HasIndex(request => new { request.CompanyId, request.TalentProfileId });
            entity.HasOne(request => request.Company)
                .WithMany(company => company.RecruitmentRequests)
                .HasForeignKey(request => request.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(request => request.TalentProfile)
                .WithMany(profile => profile.RecruitmentRequests)
                .HasForeignKey(request => request.TalentProfileId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(request => request.Status)
                .WithMany(status => status.Requests)
                .HasForeignKey(request => request.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RecruitmentRequestHistory>(entity =>
        {
            entity.ToTable("HISTORIAL_SOLICITUD_TALENTO");
            entity.HasKey(history => history.Id);
            entity.Property(history => history.Id)
                .HasColumnName("ID_HISTORIAL")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(history => history.RecruitmentRequestId)
                .HasColumnName("ID_SOLICITUD")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(history => history.PreviousStatusId).HasColumnName("ID_ESTADO_ANTERIOR");
            entity.Property(history => history.StatusId).HasColumnName("ID_ESTADO_NUEVO");
            entity.Property(history => history.EventType).HasColumnName("TIPO_EVENTO").HasMaxLength(30).IsRequired();
            entity.Property(history => history.InternalNote).HasColumnName("NOTA_INTERNA").HasColumnType("CLOB");
            entity.Property(history => history.ActorUserId)
                .HasColumnName("ID_ACTOR")
                .HasConversion(GuidStringConverter)
                .HasColumnType("VARCHAR2(36 CHAR)");
            entity.Property(history => history.CreatedAt).HasColumnName("FECHA_EVENTO").HasColumnType("TIMESTAMP(6)");
            entity.HasIndex(history => new { history.RecruitmentRequestId, history.CreatedAt });
            entity.HasOne(history => history.RecruitmentRequest)
                .WithMany(request => request.History)
                .HasForeignKey(history => history.RecruitmentRequestId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(history => history.Status)
                .WithMany()
                .HasForeignKey(history => history.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(history => history.PreviousStatus)
                .WithMany()
                .HasForeignKey(history => history.PreviousStatusId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(history => history.ActorUser)
                .WithMany()
                .HasForeignKey(history => history.ActorUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    public override int SaveChanges()
    {
        SetAuditTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetAuditTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void SetAuditTimestamps()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<User>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        foreach (var entry in ChangeTracker.Entries<Company>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        foreach (var entry in ChangeTracker.Entries<TalentProfile>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        foreach (var entry in ChangeTracker.Entries<RecruitmentRequest>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }
}
