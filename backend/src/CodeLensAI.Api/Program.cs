using CodeLensAI.Analyzers.Abstractions;
using CodeLensAI.Analyzers.Common;
using CodeLensAI.Analyzers.Java;
using CodeLensAI.Api.Middleware;
using CodeLensAI.Application.Interfaces;
using CodeLensAI.Application.Services;
using CodeLensAI.Infrastructure.AI.OpenAI;
using CodeLensAI.Infrastructure.Persistence;
using CodeLensAI.Infrastructure.Persistence.Repositories;
using CodeLensAI.Infrastructure.Persistence.SeedData;
using CodeLensAI.Infrastructure.ProcessExecution;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "CodeLens-AI API",
        Version = "v1",
        Description = "Non-executing static code analysis and AI-enriched developer review API (Phase 1: Java)."
    });
});

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:5173", "http://localhost:3000"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Database (MSSQL by default; integration tests can register InMemory in Testing environment)
if (!builder.Environment.IsEnvironment("Testing"))
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Server=(localdb)\\MSSQLLocalDB;Database=CodeLensAiDb;Trusted_Connection=True;TrustServerCertificate=True;";

    builder.Services.AddDbContext<CodeLensDbContext>(options =>
        options.UseSqlServer(connectionString));
}

// Options resolution supporting both hierarchical config and .env-style flat keys
var rulesRoot = ResolveAnalyzersRootPath(builder.Environment.ContentRootPath);
var scratchDir = Path.Combine(rulesRoot, "tmp");

var analyzerOptions = new AnalyzerOptions
{
    SemgrepCliPath = builder.Configuration["SEMGREP_CLI_PATH"]
        ?? builder.Configuration["Analyzers:SemgrepCliPath"]
        ?? "semgrep",
    PmdCliPath = builder.Configuration["PMD_CLI_PATH"]
        ?? builder.Configuration["Analyzers:PmdCliPath"]
        ?? "pmd",
    AnalysisTimeoutSeconds = int.TryParse(
        builder.Configuration["ANALYSIS_TIMEOUT_SECONDS"] ?? builder.Configuration["Analyzers:AnalysisTimeoutSeconds"],
        out var timeoutSeconds) ? timeoutSeconds : 30,
    RulesRootPath = rulesRoot,
    ScratchDirectory = scratchDir
};
builder.Services.AddSingleton(analyzerOptions);

var openAiOptions = new OpenAiOptions
{
    ApiKey = builder.Configuration["OPENAI_API_KEY"]
        ?? builder.Configuration["OpenAI:ApiKey"]
        ?? string.Empty,
    Model = builder.Configuration["OPENAI_MODEL"]
        ?? builder.Configuration["OpenAI:Model"]
        ?? "gpt-4.1-mini",
    BaseUrl = builder.Configuration["OpenAI:BaseUrl"] ?? "https://api.openai.com/v1",
    TimeoutSeconds = int.TryParse(builder.Configuration["OpenAI:TimeoutSeconds"], out var aiTimeout) ? aiTimeout : 45
};
builder.Services.AddSingleton(openAiOptions);

// Repositories & Infrastructure
builder.Services.AddScoped<ILanguageRepository, LanguageRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddSingleton<IProcessRunner, CliProcessRunner>();

builder.Services.AddHttpClient<IAiReviewClient, OpenAiResponsesClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(Math.Clamp(openAiOptions.TimeoutSeconds, 10, 120));
});

// Modular Analyzers (Phase 1: Java)
builder.Services.AddSingleton<JavaHeuristicStaticAnalyzer>();
builder.Services.AddSingleton<JavaSemgrepAnalyzer>();
builder.Services.AddSingleton<JavaPmdAnalyzer>();
builder.Services.AddSingleton<ILanguageAnalyzerModule, JavaLanguageModule>();
builder.Services.AddSingleton<IAnalyzerRegistry, AnalyzerRegistry>();
builder.Services.AddSingleton<IStaticAnalysisOrchestrator, StaticAnalysisOrchestrator>();

// Application Services
builder.Services.AddSingleton<InputValidationService>();
builder.Services.AddScoped<ILanguageService, LanguageService>();
builder.Services.AddScoped<ICodeReviewService, CodeReviewService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("FrontendPolicy");
app.MapControllers();
app.MapGet("/", (IHostEnvironment env) => env.IsDevelopment()
    ? Results.Redirect("/swagger")
    : Results.Ok(new
    {
        service = "CodeLens-AI API",
        status = "Running",
        endpoints = new[] { "/api/health", "/api/languages", "/api/reviews" }
    }));

// Initialize database schema & seed Phase 1 language metadata when running interactively
var skipAutoInit = builder.Configuration.GetValue<bool>("SkipDatabaseInitialization");
if (!skipAutoInit)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<CodeLensDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");
    try
    {
        if (dbContext.Database.IsRelational())
        {
            await dbContext.Database.EnsureCreatedAsync();
        }
        else
        {
            await dbContext.Database.EnsureCreatedAsync();
        }

        await LanguageSeedData.EnsureSeededAsync(dbContext);
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Database initialization skipped or failed; ensure SQL Server is running before handling DB requests.");
    }
}

app.Run();

static string ResolveAnalyzersRootPath(string contentRootPath)
{
    var dir = new DirectoryInfo(contentRootPath);
    while (dir is not null)
    {
        var candidate = Path.Combine(dir.FullName, "analyzers");
        if (Directory.Exists(candidate))
        {
            return candidate;
        }

        dir = dir.Parent;
    }

    return Path.Combine(contentRootPath, "analyzers");
}

public partial class Program;
