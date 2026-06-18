namespace DevPulse.Infrastructure.Data;

internal static class StoredProcedureScripts
{
    internal static readonly string[] All =
    [
        """
        CREATE OR ALTER PROCEDURE dbo.sp_GetDashboardStats
        AS
        BEGIN
            SET NOCOUNT ON;
            SELECT
                (SELECT COUNT(*) FROM dbo.Projects) AS TotalProjects,
                (SELECT COUNT(*) FROM dbo.Projects WHERE IsPublished = 1) AS PublishedProjects,
                (SELECT COUNT(*) FROM dbo.Skills) AS TotalSkills,
                (SELECT COUNT(*) FROM dbo.Experiences) AS TotalExperiences,
                (SELECT COUNT(*) FROM dbo.ContactMessages) AS TotalContactMessages,
                (SELECT COUNT(*) FROM dbo.ContactMessages WHERE IsRead = 0) AS UnreadContactMessages,
                (SELECT ISNULL(SUM(ViewCount), 0) FROM dbo.Projects) AS TotalProjectViews,
                (SELECT COUNT(*) FROM dbo.SiteVisits) AS TotalSiteVisits;
        END
        """,
        """
        CREATE OR ALTER PROCEDURE dbo.sp_GetProjectViewCounts
            @TopN INT = 10
        AS
        BEGIN
            SET NOCOUNT ON;
            SELECT TOP (@TopN)
                Id AS ProjectId, Title, ViewCount, Category
            FROM dbo.Projects
            ORDER BY ViewCount DESC, Title ASC;
        END
        """,
        """
        CREATE OR ALTER PROCEDURE dbo.sp_GetSkillDistribution
        AS
        BEGIN
            SET NOCOUNT ON;
            SELECT
                Category,
                COUNT(*) AS SkillCount,
                CAST(AVG(CAST(ProficiencyLevel AS FLOAT)) AS FLOAT) AS AverageProficiency
            FROM dbo.Skills
            GROUP BY Category
            ORDER BY Category;
        END
        """,
        """
        CREATE OR ALTER PROCEDURE dbo.sp_GetContactMessagesSummary
        AS
        BEGIN
            SET NOCOUNT ON;
            DECLARE @TodayStart DATETIME2 = CAST(GETUTCDATE() AS DATE);
            DECLARE @WeekStart DATETIME2 = DATEADD(DAY, -7, @TodayStart);
            SELECT
                (SELECT COUNT(*) FROM dbo.ContactMessages) AS TotalMessages,
                (SELECT COUNT(*) FROM dbo.ContactMessages WHERE IsRead = 0) AS UnreadMessages,
                (SELECT COUNT(*) FROM dbo.ContactMessages WHERE CreatedAt >= @TodayStart) AS TodayMessages,
                (SELECT COUNT(*) FROM dbo.ContactMessages WHERE CreatedAt >= @WeekStart) AS ThisWeekMessages;
        END
        """,
        """
        CREATE OR ALTER PROCEDURE dbo.sp_GetVisitorStatsByDate
            @Days INT = 30
        AS
        BEGIN
            SET NOCOUNT ON;
            IF @Days < 1 SET @Days = 1;
            IF @Days > 365 SET @Days = 365;
            DECLARE @StartDate DATETIME2 = DATEADD(DAY, -(@Days - 1), CAST(GETUTCDATE() AS DATE));
            ;WITH DateRange AS (
                SELECT CAST(@StartDate AS DATE) AS VisitDate
                UNION ALL
                SELECT DATEADD(DAY, 1, VisitDate) FROM DateRange
                WHERE VisitDate < CAST(GETUTCDATE() AS DATE)
            )
            SELECT dr.VisitDate, COUNT(sv.Id) AS VisitCount
            FROM DateRange dr
            LEFT JOIN dbo.SiteVisits sv ON CAST(sv.VisitedAt AS DATE) = dr.VisitDate
            GROUP BY dr.VisitDate
            ORDER BY dr.VisitDate
            OPTION (MAXRECURSION 366);
        END
        """
    ];
}
