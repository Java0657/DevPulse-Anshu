using DevPulse.Core.Entities;
using DevPulse.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DevPulse.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var environment = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("DefaultConnection is not configured.");

        await SchemaUpdater.EnsurePhase2SchemaAsync(context, logger);
        await SchemaUpdater.DeployStoredProceduresAsync(context, connectionString, logger);

        if (!await context.Users.AnyAsync())
        {
            var adminUsername = configuration["AdminSettings:Username"] ?? "admin";
            var adminEmail = configuration["AdminSettings:Email"] ?? "admin@devpulse.local";
            var adminPassword = configuration["AdminSettings:Password"];

            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                if (environment.IsProduction())
                    throw new InvalidOperationException("AdminSettings:Password must be set in production.");

                adminPassword = "Admin@123";
            }
            else if (environment.IsProduction() && adminPassword == "Admin@123")
            {
                logger.LogWarning("Default admin password detected in production. Change AdminSettings:Password immediately.");
            }

            context.Users.Add(new User
            {
                Username = adminUsername,
                Email = adminEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword),
                Role = UserRoles.Admin,
                IsActive = true
            });

            logger.LogInformation("Admin user seeded: {Username}", adminUsername);
        }

        if (!await context.Projects.AnyAsync())
        {
            context.Projects.AddRange(
                new Project
                {
                    Title = "DevPulse Portfolio Hub",
                    Description = "Personal developer portfolio with admin dashboard, JWT auth, and real-time analytics.",
                    LongDescription = "A full-stack portfolio platform built with ASP.NET Core 8 Web API and Angular. Features JWT authentication, SignalR live updates, EF Core with SQL Server, and HighCharts analytics.",
                    Technologies = "ASP.NET Core 8, C#, Angular, SQL Server, EF Core, JWT, SignalR",
                    Category = ProjectCategories.FullStack,
                    GitHubUrl = "https://github.com",
                    DisplayOrder = 1,
                    IsFeatured = true,
                    IsPublished = true
                },
                new Project
                {
                    Title = "REST API Microservice",
                    Description = "Scalable REST API with middleware pipeline, Swagger docs, and async data access.",
                    Technologies = "ASP.NET Core, C#, EF Core, Swagger, JWT",
                    Category = ProjectCategories.Backend,
                    DisplayOrder = 2,
                    IsFeatured = true,
                    IsPublished = true
                },
                new Project
                {
                    Title = "Analytics Dashboard",
                    Description = "Real-time analytics dashboard with stored procedures and HighCharts visualization.",
                    Technologies = "Angular, TypeScript, HighCharts, ADO.NET, SQL Server",
                    Category = ProjectCategories.Frontend,
                    DisplayOrder = 3,
                    IsPublished = true
                });

            logger.LogInformation("Sample projects seeded.");
        }

        if (!await context.Skills.AnyAsync())
        {
            context.Skills.AddRange(
                new Skill { Name = "ASP.NET Core", Category = SkillCategories.Backend, ProficiencyLevel = 90, DisplayOrder = 1 },
                new Skill { Name = "C#", Category = SkillCategories.Backend, ProficiencyLevel = 90, DisplayOrder = 2 },
                new Skill { Name = "REST APIs", Category = SkillCategories.Backend, ProficiencyLevel = 85, DisplayOrder = 3 },
                new Skill { Name = "JWT Authentication", Category = SkillCategories.Backend, ProficiencyLevel = 85, DisplayOrder = 4 },
                new Skill { Name = "SignalR", Category = SkillCategories.Backend, ProficiencyLevel = 80, DisplayOrder = 5 },
                new Skill { Name = "Angular", Category = SkillCategories.Frontend, ProficiencyLevel = 85, DisplayOrder = 1 },
                new Skill { Name = "TypeScript", Category = SkillCategories.Frontend, ProficiencyLevel = 85, DisplayOrder = 2 },
                new Skill { Name = "HTML5/CSS3", Category = SkillCategories.Frontend, ProficiencyLevel = 80, DisplayOrder = 3 },
                new Skill { Name = "SQL Server", Category = SkillCategories.Database, ProficiencyLevel = 85, DisplayOrder = 1 },
                new Skill { Name = "EF Core", Category = SkillCategories.Database, ProficiencyLevel = 85, DisplayOrder = 2 },
                new Skill { Name = "ADO.NET", Category = SkillCategories.Database, ProficiencyLevel = 80, DisplayOrder = 3 },
                new Skill { Name = "Git / GitHub", Category = SkillCategories.Tools, ProficiencyLevel = 85, DisplayOrder = 1 },
                new Skill { Name = "Swagger / OpenAPI", Category = SkillCategories.Tools, ProficiencyLevel = 85, DisplayOrder = 2 },
                new Skill { Name = "Postman", Category = SkillCategories.Tools, ProficiencyLevel = 80, DisplayOrder = 3 }
            );

            logger.LogInformation("Sample skills seeded.");
        }

        if (!await context.Experiences.AnyAsync())
        {
            context.Experiences.AddRange(
                new Experience
                {
                    Company = "Tech Company Pvt Ltd",
                    Role = ".NET Developer",
                    Description = "Developed REST APIs using ASP.NET Core, implemented JWT authentication, and optimized SQL Server queries with EF Core and stored procedures.",
                    StartDate = new DateTime(2022, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsCurrent = true,
                    DisplayOrder = 1
                },
                new Experience
                {
                    Company = "Software Solutions Inc",
                    Role = "Junior Developer",
                    Description = "Built Angular frontend components and integrated with backend Web APIs. Worked with SQL Server databases and ADO.NET for reporting.",
                    StartDate = new DateTime(2020, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2021, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                    IsCurrent = false,
                    DisplayOrder = 2
                });

            logger.LogInformation("Sample experiences seeded.");
        }

        await context.SaveChangesAsync();
    }
}
