using DevPulse.Core.DTOs;
using DevPulse.Core.Entities;

namespace DevPulse.Core.Interfaces;

public interface IProjectRepository
{
    Task<IEnumerable<Project>> GetAllAsync(bool publishedOnly = false);
    Task<Project?> GetByIdAsync(int id);
    Task<Project> CreateAsync(Project project);
    Task<Project?> UpdateAsync(int id, Project project);
    Task<bool> DeleteAsync(int id);
    Task IncrementViewCountAsync(int id);
}

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
}

public interface ITokenService
{
    AuthResponseDto GenerateToken(User user);
}

public interface IProjectService
{
    Task<IEnumerable<ProjectDto>> GetAllAsync(bool publishedOnly = false);
    Task<ProjectDto?> GetByIdAsync(int id, bool incrementView = false);
    Task<ProjectDto> CreateAsync(CreateProjectDto dto);
    Task<ProjectDto?> UpdateAsync(int id, UpdateProjectDto dto);
    Task<bool> DeleteAsync(int id);
}
