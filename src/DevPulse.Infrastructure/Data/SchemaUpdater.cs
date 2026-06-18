using DevPulse.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DevPulse.Infrastructure.Data;

public static class SchemaUpdater
{
    private const string SiteVisitsTableSql = """
        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SiteVisits' AND schema_id = SCHEMA_ID('dbo'))
        BEGIN
            CREATE TABLE dbo.SiteVisits (
                Id        INT IDENTITY(1,1) PRIMARY KEY,
                PagePath  NVARCHAR(300) NOT NULL,
                VisitedAt DATETIME2     NOT NULL,
                CreatedAt DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
                UpdatedAt DATETIME2     NULL
            );
            CREATE INDEX IX_SiteVisits_VisitedAt ON dbo.SiteVisits (VisitedAt);
        END
        """;

    public static async Task EnsurePhase2SchemaAsync(ApplicationDbContext context, ILogger logger)
    {
        await context.Database.EnsureCreatedAsync();

        if (context.Database.IsSqlServer())
        {
            await context.Database.ExecuteSqlRawAsync(SiteVisitsTableSql);
            logger.LogInformation("Phase 2 schema verified (SQL Server SiteVisits table).");
        }
        else
        {
            logger.LogInformation("Phase 2 schema verified ({Provider}).", context.Database.ProviderName);
        }
    }

    public static async Task DeployStoredProceduresAsync(ApplicationDbContext context, string connectionString, ILogger logger)
    {
        if (!context.Database.IsSqlServer())
        {
            logger.LogInformation("Skipping stored procedures for {Provider}. Using EF analytics fallback.", context.Database.ProviderName);
            return;
        }

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        foreach (var batch in StoredProcedureScripts.All)
        {
            await using var command = new SqlCommand(batch, connection);
            await command.ExecuteNonQueryAsync();
        }

        logger.LogInformation("Stored procedures deployed successfully.");
    }
}
