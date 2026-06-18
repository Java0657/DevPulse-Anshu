using DevPulse.Core.DTOs;
using DevPulse.Core.Entities;

namespace DevPulse.Core.Interfaces;

public interface ISkillRepository
{
    Task<IEnumerable<Skill>> GetAllAsync(string? category = null);
    Task<Skill?> GetByIdAsync(int id);
    Task<Skill> CreateAsync(Skill skill);
    Task<Skill?> UpdateAsync(int id, Skill skill);
    Task<bool> DeleteAsync(int id);
}

public interface IExperienceRepository
{
    Task<IEnumerable<Experience>> GetAllAsync();
    Task<Experience?> GetByIdAsync(int id);
    Task<Experience> CreateAsync(Experience experience);
    Task<Experience?> UpdateAsync(int id, Experience experience);
    Task<bool> DeleteAsync(int id);
}

public interface IContactRepository
{
    Task<IEnumerable<ContactMessage>> GetAllAsync(bool unreadOnly = false);
    Task<ContactMessage?> GetByIdAsync(int id);
    Task<ContactMessage> CreateAsync(ContactMessage message);
    Task<ContactMessage?> MarkAsReadAsync(int id);
    Task<bool> DeleteAsync(int id);
}

public interface ISiteVisitRepository
{
    Task LogVisitAsync(string pagePath);
}

public interface IAnalyticsRepository
{
    Task<DashboardAnalyticsDto> GetDashboardStatsAsync();
    Task<IEnumerable<ProjectViewCountDto>> GetProjectViewCountsAsync(int top = 10);
    Task<IEnumerable<SkillDistributionDto>> GetSkillDistributionAsync();
    Task<ContactSummaryDto> GetContactMessagesSummaryAsync();
    Task<IEnumerable<DailyVisitStatDto>> GetVisitorStatsByDateAsync(int days = 30);
}

public interface ISkillService
{
    Task<IEnumerable<SkillDto>> GetAllAsync(string? category = null);
    Task<SkillDto?> GetByIdAsync(int id);
    Task<SkillDto> CreateAsync(CreateSkillDto dto);
    Task<SkillDto?> UpdateAsync(int id, UpdateSkillDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface IExperienceService
{
    Task<IEnumerable<ExperienceDto>> GetAllAsync();
    Task<ExperienceDto?> GetByIdAsync(int id);
    Task<ExperienceDto> CreateAsync(CreateExperienceDto dto);
    Task<ExperienceDto?> UpdateAsync(int id, UpdateExperienceDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface IContactService
{
    Task<IEnumerable<ContactMessageDto>> GetAllAsync(bool unreadOnly = false);
    Task<ContactMessageDto?> GetByIdAsync(int id);
    Task<ContactMessageDto> SubmitAsync(CreateContactMessageDto dto);
    Task<ContactMessageDto?> MarkAsReadAsync(int id);
    Task<bool> DeleteAsync(int id);
}

public interface IAnalyticsService
{
    Task TrackVisitAsync(string pagePath);
    Task<DashboardAnalyticsDto> GetDashboardAsync();
    Task<IEnumerable<ProjectViewCountDto>> GetProjectViewCountsAsync(int top = 10);
    Task<IEnumerable<SkillDistributionDto>> GetSkillDistributionAsync();
    Task<ContactSummaryDto> GetContactSummaryAsync();
    Task<IEnumerable<DailyVisitStatDto>> GetVisitorStatsAsync(int days = 30);
}
