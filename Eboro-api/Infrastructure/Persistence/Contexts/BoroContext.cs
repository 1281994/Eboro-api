using Eboro_api.Features.Customer.Models;
using Eboro_api.Infrastructure.Persistence.Contexts.Configurations;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Infrastructure.Persistence.Contexts;

public partial class BoroContext : DbContext
{
    public BoroContext()
    {
    }

    public BoroContext(DbContextOptions<BoroContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustomerFile> CustomerFiles { get; set; }

    public virtual DbSet<CustomerRoutePoint> CustomerRoutePoints { get; set; }

    public virtual DbSet<CustomerVisitHistory> CustomerVisitHistories { get; set; }

    public virtual DbSet<ConsultedSource> ConsultedSources { get; set; }

    public virtual DbSet<Questions> Questions { get; set; }

    public virtual DbSet<MacroCriterion> MacroCriteria { get; set; }

    public virtual DbSet<MacroCriterionWeight> MacroCriterionWeights { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Answers> Answers { get; set; }

    public virtual DbSet<EmployeeReact> EmployeeReacts { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Prospect> Prospects { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<RouteAssignment> RouteAssignments { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserDevice> UserDevices { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<QualitativeEvaluation> QualitativeEvaluations { get; set; }

    public virtual DbSet<QualitativeEvaluationDetail> QualitativeEvaluationDetails { get; set; }

    public virtual DbSet<QuantitativeEvaluation> QuantitativeEvaluations { get; set; }

    public virtual DbSet<QuantitativeEvaluationDetail> QuantitativeEvaluationDetails { get; set; }

    public virtual DbSet<QualitativeAnalysis> QualitativeAnalyses { get; set; }

    public virtual DbSet<QualitativeAnalysisDetail> QualitativeAnalysisDetails { get; set; }

    public virtual DbSet<Questionnaire> Questionnaires { get; set; }

    public virtual DbSet<RiskParameterCatalog> RiskParameterCatalogs { get; set; }

    public virtual DbSet<RiskOptionCatalog> RiskOptionCatalogs { get; set; }

    public virtual DbSet<RiskLevelCatalog> RiskLevelCatalogs { get; set; }

    public virtual DbSet<ProspectRiskEvaluation> ProspectRiskEvaluations { get; set; }

    public virtual DbSet<ProspectRiskEvaluationDetail> ProspectRiskEvaluationDetails { get; set; }

    public virtual DbSet<Area> Areas { get; set; }

    public virtual DbSet<ArticleType> ArticleTypes { get; set; }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<CommerceCategory> CommerceCategories { get; set; }

    public virtual DbSet<CustomerClassification> CustomerClassifications { get; set; }

    public virtual DbSet<CustomerProfile> CustomerProfiles { get; set; }

    public virtual DbSet<CustomerItems> CustomerItems { get; set; }

    public virtual DbSet<EconomicActivity> EconomicActivities { get; set; }

    public virtual DbSet<FinalBeneficiary> FinalBeneficiaries { get; set; }

    public virtual DbSet<HeritageDetail> HeritageDetails { get; set; }

    public virtual DbSet<HeritageEvaluation> HeritageEvaluations { get; set; }

    public virtual DbSet<IncomeFrequency> IncomeFrequencies { get; set; }

    public virtual DbSet<Kinship> Kinships { get; set; }

    public virtual DbSet<ListAsset> ListAssets { get; set; }

    public virtual DbSet<MaritalStatus> MaritalStatuses { get; set; }

    public virtual DbSet<PersonalReference> PersonalReferences { get; set; }

    public virtual DbSet<SourceIncome> SourceIncomes { get; set; }

    public virtual DbSet<TransactionProfile> TransactionProfiles { get; set; }

    public virtual DbSet<Warranty> Warranties { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=Boro;Username=postgres;Password=123456");

        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ECustomer());

        modelBuilder.ApplyConfiguration(new EAuditLog());

        modelBuilder.ApplyConfiguration(new ECustomerFile());
 
        modelBuilder.ApplyConfiguration(new ECustomerRoutePoint());

        modelBuilder.ApplyConfiguration(new ECustomerVisitHistory());

        modelBuilder.ApplyConfiguration(new EConsultedSource());

        modelBuilder.ApplyConfiguration(new EQuestion());


        modelBuilder.ApplyConfiguration(new EMacroCriterion());

        modelBuilder.ApplyConfiguration(new EMacroCriterionWeight());

        modelBuilder.ApplyConfiguration(new EAnswers());

        modelBuilder.ApplyConfiguration(new EEmployee());

        modelBuilder.ApplyConfiguration(new EEmployeeReact());

        modelBuilder.ApplyConfiguration(new EPermission());
    
        modelBuilder.ApplyConfiguration(new EProspect());

        modelBuilder.ApplyConfiguration(new ERole());

        modelBuilder.ApplyConfiguration(new ERolePermission());

        modelBuilder.ApplyConfiguration(new ERouteAssignment());

        modelBuilder.ApplyConfiguration(new EUser()); 

        modelBuilder.ApplyConfiguration(new EUserRole());

        modelBuilder.ApplyConfiguration(new EUserDevice());

        modelBuilder.ApplyConfiguration(new EQualitativeEvaluation());

        modelBuilder.ApplyConfiguration(new EQualitativeEvaluationDetail());

        modelBuilder.ApplyConfiguration(new EQuantitativeEvaluation());

        modelBuilder.ApplyConfiguration(new EQuantitativeEvaluationDetail());

        modelBuilder.ApplyConfiguration(new EQualitativeAnalysis());

        modelBuilder.ApplyConfiguration(new EQualitativeAnalysisDetail());

        modelBuilder.ApplyConfiguration(new EQuestionnaire());

        modelBuilder.ApplyConfiguration(new ERiskParameterCatalog());

        modelBuilder.ApplyConfiguration(new ERiskOptionCatalog());

        modelBuilder.ApplyConfiguration(new ERiskLevelCatalog());

        modelBuilder.ApplyConfiguration(new EProspectRiskEvaluation());

        modelBuilder.ApplyConfiguration(new EProspectRiskEvaluationDetail());

        modelBuilder.ApplyConfiguration(new EArea());

        modelBuilder.ApplyConfiguration(new EArticleType());

        modelBuilder.ApplyConfiguration(new EBranch());

        modelBuilder.ApplyConfiguration(new EBrand());

        modelBuilder.ApplyConfiguration(new ECommerceCategory());

        modelBuilder.ApplyConfiguration(new ECustomerClassification());

        modelBuilder.ApplyConfiguration(new ECustomerProfile());

        modelBuilder.ApplyConfiguration(new ECustomerItems());

        modelBuilder.ApplyConfiguration(new EEconomicActivity());

        modelBuilder.ApplyConfiguration(new EFinalBeneficiary());

        modelBuilder.ApplyConfiguration(new EHeritageDetail());

        modelBuilder.ApplyConfiguration(new EHeritageEvaluation());

        modelBuilder.ApplyConfiguration(new EIncomeFrequency());

        modelBuilder.ApplyConfiguration(new EKinship());

        modelBuilder.ApplyConfiguration(new EListAsset());

        modelBuilder.ApplyConfiguration(new EMaritalStatus());

        modelBuilder.ApplyConfiguration(new EPersonalReference());

        modelBuilder.ApplyConfiguration(new ESourceIncome());

        modelBuilder.ApplyConfiguration(new ETransactionProfile());

        modelBuilder.ApplyConfiguration(new EWarranty());


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
