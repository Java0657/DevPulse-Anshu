using DevPulse.Core.DTOs;
using DevPulse.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPulse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;
    private readonly IRealtimeNotifier _realtimeNotifier;

    public AnalyticsController(
        IAnalyticsService analyticsService,
        IRealtimeNotifier realtimeNotifier)
    {
        _analyticsService = analyticsService;
        _realtimeNotifier = realtimeNotifier;
    }

    /// <summary>Track a page visit (public).</summary>
    [HttpPost("track")]
    [AllowAnonymous]
    public async Task<IActionResult> TrackVisit([FromBody] TrackVisitDto dto)
    {
        await _analyticsService.TrackVisitAsync(dto.PagePath);
        await _realtimeNotifier.BroadcastLiveStatsAsync();
        return Ok(ApiResponse.Ok("Visit tracked."));
    }

    /// <summary>Dashboard overview stats via ADO.NET stored procedure (admin).</summary>
    [HttpGet("dashboard")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetDashboard()
    {
        var stats = await _analyticsService.GetDashboardAsync();
        return Ok(ApiResponse<DashboardAnalyticsDto>.Ok(stats));
    }

    /// <summary>Top projects by view count via stored procedure (admin).</summary>
    [HttpGet("project-views")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetProjectViews([FromQuery] int top = 10)
    {
        if (top is < 1 or > 50) top = 10;
        var data = await _analyticsService.GetProjectViewCountsAsync(top);
        return Ok(ApiResponse<IEnumerable<ProjectViewCountDto>>.Ok(data));
    }

    /// <summary>Skill distribution by category via stored procedure (admin).</summary>
    [HttpGet("skill-distribution")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetSkillDistribution()
    {
        var data = await _analyticsService.GetSkillDistributionAsync();
        return Ok(ApiResponse<IEnumerable<SkillDistributionDto>>.Ok(data));
    }

    /// <summary>Contact messages summary via stored procedure (admin).</summary>
    [HttpGet("contact-summary")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetContactSummary()
    {
        var data = await _analyticsService.GetContactSummaryAsync();
        return Ok(ApiResponse<ContactSummaryDto>.Ok(data));
    }

    /// <summary>Daily visitor stats via stored procedure (admin).</summary>
    [HttpGet("visitor-stats")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetVisitorStats([FromQuery] int days = 30)
    {
        if (days is < 1 or > 365) days = 30;
        var data = await _analyticsService.GetVisitorStatsAsync(days);
        return Ok(ApiResponse<IEnumerable<DailyVisitStatDto>>.Ok(data));
    }
}
