using DevPulse.Core.Interfaces;
using DevPulse.Infrastructure.Data;
using DevPulse.Infrastructure.Repositories;
using DevPulse.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DevPulse.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var useSqlite = configuration.GetValue("Database:UseSqlite", environment.IsDevelopment());

        if (useSqlite)
        {
            var sqliteConnection = configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=devpulse.db";

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(sqliteConnection));

            services.AddScoped<IAnalyticsRepository, AnalyticsEfRepository>();
        }
        else
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.EnableRetryOnFailure(3)));

            services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
        }

        services.AddSingleton<ILiveVisitorTracker, LiveVisitorTracker>();

        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ISkillRepository, SkillRepository>();
        services.AddScoped<IExperienceRepository, ExperienceRepository>();
        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<ISiteVisitRepository, SiteVisitRepository>();

        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ISkillService, SkillService>();
        services.AddScoped<IExperienceService, ExperienceService>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();

        return services;
    }
}
