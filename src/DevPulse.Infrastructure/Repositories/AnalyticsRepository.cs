using System.Data;
using DevPulse.Core.DTOs;
using DevPulse.Core.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace DevPulse.Infrastructure.Repositories;

public class AnalyticsRepository : IAnalyticsRepository
{
    private readonly string _connectionString;

    public AnalyticsRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is not configured.");
    }

    public async Task<DashboardAnalyticsDto> GetDashboardStatsAsync()
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_GetDashboardStats", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return new DashboardAnalyticsDto();

        return new DashboardAnalyticsDto
        {
            TotalProjects = reader.GetInt32(reader.GetOrdinal("TotalProjects")),
            PublishedProjects = reader.GetInt32(reader.GetOrdinal("PublishedProjects")),
            TotalSkills = reader.GetInt32(reader.GetOrdinal("TotalSkills")),
            TotalExperiences = reader.GetInt32(reader.GetOrdinal("TotalExperiences")),
            TotalContactMessages = reader.GetInt32(reader.GetOrdinal("TotalContactMessages")),
            UnreadContactMessages = reader.GetInt32(reader.GetOrdinal("UnreadContactMessages")),
            TotalProjectViews = reader.GetInt32(reader.GetOrdinal("TotalProjectViews")),
            TotalSiteVisits = reader.GetInt32(reader.GetOrdinal("TotalSiteVisits"))
        };
    }

    public async Task<IEnumerable<ProjectViewCountDto>> GetProjectViewCountsAsync(int top = 10)
    {
        var results = new List<ProjectViewCountDto>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_GetProjectViewCounts", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add(new SqlParameter("@TopN", SqlDbType.Int) { Value = top });

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(new ProjectViewCountDto
            {
                ProjectId = reader.GetInt32(reader.GetOrdinal("ProjectId")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                ViewCount = reader.GetInt32(reader.GetOrdinal("ViewCount")),
                Category = reader.GetString(reader.GetOrdinal("Category"))
            });
        }

        return results;
    }

    public async Task<IEnumerable<SkillDistributionDto>> GetSkillDistributionAsync()
    {
        var results = new List<SkillDistributionDto>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_GetSkillDistribution", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(new SkillDistributionDto
            {
                Category = reader.GetString(reader.GetOrdinal("Category")),
                SkillCount = reader.GetInt32(reader.GetOrdinal("SkillCount")),
                AverageProficiency = reader.GetDouble(reader.GetOrdinal("AverageProficiency"))
            });
        }

        return results;
    }

    public async Task<ContactSummaryDto> GetContactMessagesSummaryAsync()
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_GetContactMessagesSummary", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return new ContactSummaryDto();

        return new ContactSummaryDto
        {
            TotalMessages = reader.GetInt32(reader.GetOrdinal("TotalMessages")),
            UnreadMessages = reader.GetInt32(reader.GetOrdinal("UnreadMessages")),
            TodayMessages = reader.GetInt32(reader.GetOrdinal("TodayMessages")),
            ThisWeekMessages = reader.GetInt32(reader.GetOrdinal("ThisWeekMessages"))
        };
    }

    public async Task<IEnumerable<DailyVisitStatDto>> GetVisitorStatsByDateAsync(int days = 30)
    {
        var results = new List<DailyVisitStatDto>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_GetVisitorStatsByDate", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add(new SqlParameter("@Days", SqlDbType.Int) { Value = days });

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(new DailyVisitStatDto
            {
                VisitDate = reader.GetDateTime(reader.GetOrdinal("VisitDate")),
                VisitCount = reader.GetInt32(reader.GetOrdinal("VisitCount"))
            });
        }

        return results;
    }
}
