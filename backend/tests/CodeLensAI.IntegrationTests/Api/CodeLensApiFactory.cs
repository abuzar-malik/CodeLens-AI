using CodeLensAI.Infrastructure.Persistence;
using CodeLensAI.Infrastructure.Persistence.SeedData;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CodeLensAI.IntegrationTests.Api;

public sealed class CodeLensApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"CodeLensTestDb_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SkipDatabaseInitialization"] = "true",
                ["OPENAI_API_KEY"] = ""
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<CodeLensDbContext>>();
            services.RemoveAll<DbContextOptions<CodeLensDbContext>>();
            services.RemoveAll<CodeLensDbContext>();

            services.AddDbContext<CodeLensDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));

            using var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CodeLensDbContext>();
            db.Database.EnsureCreated();
            LanguageSeedData.EnsureSeededAsync(db).GetAwaiter().GetResult();
        });
    }
}
