using System.Reflection;
using System.IO;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Annotations;
using Scalar.AspNetCore;
using Eboro_api.Application.Authorization;
using Eboro_api.Features.Authentication.Services;
using Eboro_api.Features.Customer.Services.Commands.RegisterVisit;
using Eboro_api.Features.Customer.Services.Commands.UpdateCustomerLocation;
using Eboro_api.Features.Customer.Services.Queries.GetByEmployee;
using Eboro_api.Features.Customer.Services.Queries.getCustomerInfo;
using Eboro_api.Features.Customer.Services.Commands.DeleteCustomer;
using Eboro_api.Features.Customer.Services.Commands.TransferCustomer;
using Eboro_api.Features.Employee.Services;
using Eboro_api.Features.Employee.Services.Commands.CreateEmployee;
using Eboro_api.Features.Employee.Services.Commands.RouteAssignment;
using Eboro_api.Features.Employee.Services.Commands.UpdateEmployee;
using Eboro_api.Features.Employee.Services.Commands.UpdateEmployeeStatus;
using Eboro_api.Features.Employee.Services.Queries.GetClaimsRole;
using Eboro_api.Features.Employee.Services.Queries.GetCreditOfficers;
using Eboro_api.Features.Employee.Services.Queries.GetEmployeeRoutes;
using Eboro_api.Features.Employee.Services.Queries.GetEmployees;
using Eboro_api.Features.Employee.Services.Queries.GetRoles;
using Eboro_api.Features.Login.Services.Commands.Logout;
using Eboro_api.Features.Prospect.Services;
using Eboro_api.Features.Prospect.Services.Commands.AddProspect;
using Eboro_api.Features.Prospect.Services.Commands.ConvertToCustomer;
using Eboro_api.Features.Prospect.Services.Commands.RejectProspect;
using Eboro_api.Features.Prospect.Services.Commands.RegisterFirstProspection;
using Eboro_api.Features.Prospect.Services.Commands.UpdateProspect;
using Eboro_api.Features.Prospect.Services.Queries.GetProspects;
using Eboro_api.Features.Prospect.Services.Queries.GetProspectsByEmployee;
using Eboro_api.Features.Tracking.Application.Queries.GetClientByRole;
using Eboro_api.Features.Tracking.Application.Queries.GetConnectedClients;
using Eboro_api.Features.Tracking.Commands.ConnectClient;
using Eboro_api.Features.Tracking.Commands.DisconnectClient;
using Eboro_api.Features.Tracking.Commands.SendToRole;
using Eboro_api.Features.Tracking.Domain.Contracts;
using Eboro_api.Features.Tracking.Infrastructure;
using Eboro_api.Features.Tracking.Presentation;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Infrastructure.Providers.Storage;
using Eboro_api.Infrastructure.Providers.Storage.Configuration;
using Eboro_api.Shared.Abstractions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.WebSockets;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Eboro_api.Features.Prospect.Services.Commands.DeleteProspect;
using Eboro_api.Features.Customer.Services.Queries;
using Eboro_api.Features.Customer.Services.Commands.UpdateInfoAndFiles;
using Eboro_api.Features.Employee.Services.Queries.GetAccessRegistry;
using Eboro_api.Features.DashboardWeb.Services;
using Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsAttendedByPromoter;
using Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsApprovedVsRejected;
using Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsAmountsApprovedVsPending;
using Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsAmountsByZoneCurrentMonth;
using Eboro_api.Features.Reporting.Services.Queries.GetProspectsSummaryQuery;
using Eboro_api.Features.Reporting.Services.Queries.GetCustomerByZoneGeoQuery;
using Eboro_api.Features.Reporting.Services.Queries.GetCustomersApprovedByZoneQuery;
using Eboro_api.Features.Reporting.Services.Queries.GetProspectsRejectedByZoneQuery;
using Eboro_api.Features.Reporting.Services;
using Eboro_api.Features.Employee.Services.Commands.CreateRole;
using Eboro_api.Features.Employee.Services.Commands.UpdateRole;
using Eboro_api.Features.FastSearch.Services.Queries;
using Eboro_api.Features.FastSearch.Services;
using Eboro_api.Features.CreditEvaluation.Services;
using Eboro_api.Features.CreditEvaluation.Services.Commands.AssignMacroCriterionQuestionOptions;
using Eboro_api.Features.CreditEvaluation.Services.Commands.CreateCreditEvaluation;
using Eboro_api.Features.CreditEvaluation.Services.Queries.GetCreditEvaluationsByProspect;
using Eboro_api.Features.CreditEvaluation.Services.Queries.GetQualitativeEvaluationOptions;
using Eboro_api.Features.CreditEvaluation.Services.Queries.GetQuestionnaires;
using Eboro_api.Features.CreditEvaluation.Services.Queries.GetMacroCriteria;
using Eboro_api.Features.PIC.Services;
using Eboro_api.Features.PIC.Services.Commands.CreatePic;
using Eboro_api.Features.PIC.Services.Queries.GetCustomerPic;
using Eboro_api.Features.PIC.Services.Queries.GetPicCatalogs;
using Eboro_api.Features.RiskEvaluation.Services;
using Eboro_api.Features.RiskEvaluation.Services.Commands.CreateProspectRiskEvaluation;
using Eboro_api.Features.RiskEvaluation.Services.Queries.GetRiskEvaluationCatalog;
using Eboro_api.Features.RiskEvaluation.Services.Queries.GetRiskEvaluationsByProspect;
var builder = WebApplication.CreateBuilder(args);

// cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddOpenApi();

// WebSockets
builder.Services.AddWebSockets(options =>
{
    options.KeepAliveInterval = TimeSpan.FromSeconds(30);
});
//aws settings
builder.Services.Configure<AwsSettings>(builder.Configuration.GetSection("AWS"));
// Registry
builder.Services.AddSingleton<IWebSocketRegistry, WebSocketRegistry>();
// Command handlers
builder.Services.AddScoped<ICommandHandler<ConnectClientCommand>, ConnectClientCommandHandler>();
builder.Services.AddScoped<ICommandHandler<SendToRoleCommand>, SendToRoleCommandHandler>();
builder.Services.AddScoped<ICommandHandler<DisconnectClientCommand>, DisconnectClientCommandHandler>();


// Query handlers (si vas a exponer endpoints HTTP para consultar estado)
builder.Services.AddScoped<IQueryHandler<GetClientByRoleQuery, bool>, GetClientByRoleQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetConnectedClientsQuery, IReadOnlyCollection<string>>, GetConnectedClientsQueryHandler>();

// Middleware endpoint
builder.Services.AddTransient<WebSocketEndpoint>();

// configure connection string
var connectionString = builder.Configuration.GetConnectionString("DevelopmentConnection");

if (string.IsNullOrEmpty(connectionString))
{
    throw new ApplicationException("Connection string 'DevelopmentConnection' not found.");
}

// add shared db context
builder.Services.AddDbContext<BoroContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<ICommandHandler<UpdateCustomerLocationCommand>, UpdateCustomerLocationCommandHandler>();

//customer
builder.Services.AddScoped<IQueryHandler<GetCustomerByEmployeeQuery, CustomersByEmployeeResponse>, GetCustomerByEmployeeQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetCustomerInfoQuery, List<CustomerInfoResponse>>, GetCustomerInfoQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetProspectsQuery, List<ProspectsInfoResponse>>,  GetProspectQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetProspectsByEmployeeQuery, ProspectsByEmployeeResponse>, GetProspectsByEmployeeQueryHandler>();
builder.Services.AddScoped<ICommandHandler<AddProspectCommand>, AddProspectCommandHandler>();
builder.Services.AddScoped<ICommandHandler<RegisterFirstProspectionCommand>, RegisterFirstProspectionCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateCustomerLocationCommand>, UpdateCustomerLocationCommandHandler>();
builder.Services.AddScoped<ICommandHandler<ConvertToCustomerCommand>, ConvertToCustomerCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateProspectCommand>, UpdateProspectCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateFilesAndInfoCommand>, UpdateFilesAndInfoCommandHandler>();
builder.Services.AddScoped<ICommandHandler<RejectProspectCommand>, RejectProspectCommandHandler>();
builder.Services.AddScoped<ICommandHandler<RegisterVisitCommand>, RegisterVisitCommandHandler>();
builder.Services.AddScoped<ICommandHandler<DeleteProspectCommand>, DeleteProspectCommandHandler>();
builder.Services.AddScoped<ICommandHandler<DeleteCustomerCommand>, DeleteCustomerCommandHandler>();
builder.Services.AddScoped<IQueryHandler<ProspectsApprovedVsRejectedQuery, Eboro_api.Features.DashboardWeb.Services.Responses>, ProspectsApprovedVsRejectedQueryHandler>();
builder.Services.AddScoped<IQueryHandler<ProspectsAttendedByPromoterQuery, List<ProspectsByPromoterResponse>>, ProspectsAttendedByPromoterQueryHandler>();
builder.Services.AddScoped<IQueryHandler<ProspectsAmountsApprovedVsPendingQuery, ProspectsAmountsResponse>, ProspectsAmountsApprovedVsPendingQueryHandler>();
builder.Services.AddScoped<IQueryHandler<ProspectsAmountsByZoneCurrentMonthQuery, List<ProspectsAmountsByZoneResponse>>, ProspectsAmountsByZoneCurrentMonthQueryHandler>();
// customer transfer
builder.Services.AddScoped<ICommandHandler<TransferCustomerCommand>, TransferCustomerCommandHandler>();
// customer by route 
//builder.Services.AddScoped<IQueryHandler<GetCustomersByRouteQuery, CustomerInfoByRouteResponse>, GetCustomersByRouteQueryHandler>();
// employee
builder.Services.AddScoped<ICommandHandler<createEmployeeCommand>, createEmployeeCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetEmployeesQuery, List<UserWithEmployeeAndRolesResponse>>, GetEmployeesQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetCreditOfficersQuery, List<creditOfficerResponse>>, GetCreditOfficersQueryHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateEmployeeStatusCommand>, UpdateEmployeeStatusCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateEmployeeCommand>, UpdateEmployeeCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetRolesQuery, List<RolesResponse>>, GetRolesQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetClaimsRoleQuery, RoleClaimResponse>, GetClaimsRoleQueryHandler>();
builder.Services.AddScoped<ICommandHandler<LogoutCommand>, LogoutCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetAccessRegistryQuery, List<EmployeeAccessRegistryResponse>>, GetAccessRegistryQueryHandler>();
builder.Services.AddScoped<ICommandHandler<CreateRoleCommand>, CreateRoleCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateRoleCommand>, UpdateRoleCommandHandler>();
// Reporting
builder.Services.AddScoped<IQueryHandler<GetProspectsSummaryQuery, ProspectsSummaryResponse>, GetProspectsSummaryQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetCustomersApprovedByZoneQuery, CustomersApprovedByZoneResponse>, GetCustomersApprovedByZoneQueryHandler>();
// Register rejected-by-zone reporting handler
builder.Services.AddScoped<IQueryHandler<GetProspectsRejectedByZoneQuery, CustomersRejectedByZoneResponse>, GetProspectsRejectedByZoneQueryHandler>();
// Register georeference-by-zone reporting handler
builder.Services.AddScoped<IQueryHandler<GetCustomerByZoneGeoQuery, GetCustomerByZoneGeoResponse>, GetCustomerByZoneGeoQueryHandler>();
//routes
builder.Services.AddScoped<ICommandHandler<RouteAssignmentCommand>, RouteAssignmentCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetEmployeeRoutesQuery, List<EmployeeRoutesResponse>>, GetEmployeeRoutesQueryHandler>();
// Fast Search
builder.Services.AddScoped<IQueryHandler<FastSearchQuery, FastSearchResponse>, FastSearchQueryHandler>();

// Credit Evaluation (Qualitative Evaluation)
builder.Services.AddScoped<ICommandHandler<CreateCreditEvaluationCommand>, CreateCreditEvaluationCommandHandler>();
builder.Services.AddScoped<ICommandHandler<AssignMacroCriterionQuestionOptionsCommand>, AssignMacroCriterionQuestionOptionsCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetCreditEvaluationsByProspectQuery, CreditEvaluationsByCustomerResponse>, GetCreditEvaluationsByProspectQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetQualitativeEvaluationOptionsQuery, List<EvaluationOptionConsultedSourceResponse>>, GetQualitativeEvaluationOptionsQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetQuestionnairesQuery, List<QuestionnaireResponse>>, GetQuestionnairesQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetMacroCriteriaQuery, List<MacroCriterionResponse>>, GetMacroCriteriaQueryHandler>();

// PIC
builder.Services.AddScoped<ICommandHandler<CreatePicCommand>, CreatePicCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetPicCatalogsQuery, PicCatalogsResponse>, GetPicCatalogsQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetCustomerPicQuery, CustomerPicResponse?>, GetCustomerPicQueryHandler>();

// Risk Evaluation
builder.Services.AddScoped<ICommandHandler<CreateProspectRiskEvaluationCommand>, CreateProspectRiskEvaluationCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetRiskEvaluationCatalogQuery, RiskEvaluationCatalogResponse>, GetRiskEvaluationCatalogQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetRiskEvaluationsByProspectQuery, ProspectRiskEvaluationsByProspectResponse>, GetRiskEvaluationsByProspectQueryHandler>();

// storage
builder.Services.AddScoped<IStorageProvider, DigitalOceanStorageProvider>();

// Add services to the container.
var key = builder.Configuration.GetSection("JwtAuthenticationParams").GetValue<string>("PrivateKey");
if (key == null)
{
    throw new ApplicationException("JWT Private key not found in configuration");
}


builder.Services.AddControllers();
builder.Services.AddAuthentication(X =>
{
    X.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    X.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}
).AddJwtBearer(X =>
{
    X.RequireHttpsMetadata = false;
    X.SaveToken = true;
    X.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.ASCII.GetBytes(key)),
        ValidateIssuer = true,
        ValidIssuer = "Eboro_Main",
        ValidateAudience = true,
        ValidAudience = "Eboro_Main",
    };

});

// add authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(IdentityData.employeeUserPolicy, policy => policy.RequireRole("Oficial de crédito"));
}
);
// Register JwtAuthenticateManager as scoped to avoid capturing a long-lived DbContext instance
builder.Services.AddScoped<IJwtAuthenticationManager>(sp => new JwtAuthenticateManager(key, sp.GetRequiredService<BoroContext>()))
;
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Eboro API", Version = "v1" });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

    options.EnableAnnotations();
    options.DocumentFilter<WebSocketDocumentFilter>();
});

var app = builder.Build();
app.UseCors("CorsPolicy");
app.UseWebSockets();

// Ruta WS: ws(s)://.../ws/track?role=Oficial
app.Map("/ws/track", x => x.UseMiddleware<WebSocketEndpoint>());


app.MapGet("/tracking/connected", async (IQueryHandler<GetConnectedClientsQuery, IReadOnlyCollection<string>> handler) =>
{
    var roles = await handler.Handle(new GetConnectedClientsQuery());
    return Results.Ok(roles);
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    // Redirect root URL to Scalar UI
    app.MapGet("/", context =>
    {
        context.Response.Redirect("/scalar");
        return Task.CompletedTask;
    });
}
else
{
    app.MapGet("/", () => Results.Ok(new
    {
        message = "Eboro API está operativa.",
        info = "La documentación Scalar está disponible solo en entornos de desarrollo."
    }));
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
