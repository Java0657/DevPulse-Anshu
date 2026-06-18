using DevPulse.Core.DTOs;
using DevPulse.Core.Exceptions;
using DevPulse.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPulse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    /// <summary>Get all published projects (public).</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProjectDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] bool includeUnpublished = false)
    {
        var publishedOnly = !includeUnpublished || !User.IsInRole("Admin");
        var projects = await _projectService.GetAllAsync(publishedOnly);
        return Ok(ApiResponse<IEnumerable<ProjectDto>>.Ok(projects));
    }

    /// <summary>Get project by ID. Increments view count for public access.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var incrementView = !User.IsInRole("Admin");
        var project = await _projectService.GetByIdAsync(id, incrementView);

        if (project is null)
            throw new NotFoundException($"Project with ID {id} not found.");

        return Ok(ApiResponse<ProjectDto>.Ok(project));
    }

    /// <summary>Create a new project (admin only).</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProjectDto dto)
    {
        var project = await _projectService.CreateAsync(dto);
        return CreatedAtAction(
            nameof(GetById),
            new { id = project.Id },
            ApiResponse<ProjectDto>.Ok(project, "Project created successfully."));
    }

    /// <summary>Update an existing project (admin only).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProjectDto dto)
    {
        var project = await _projectService.UpdateAsync(id, dto);

        if (project is null)
            throw new NotFoundException($"Project with ID {id} not found.");

        return Ok(ApiResponse<ProjectDto>.Ok(project, "Project updated successfully."));
    }

    /// <summary>Delete a project (admin only).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _projectService.DeleteAsync(id);

        if (!deleted)
            throw new NotFoundException($"Project with ID {id} not found.");

        return Ok(ApiResponse.Ok("Project deleted successfully."));
    }
}
