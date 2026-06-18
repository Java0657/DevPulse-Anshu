using DevPulse.Core.DTOs;
using DevPulse.Core.Exceptions;
using DevPulse.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPulse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExperienceController : ControllerBase
{
    private readonly IExperienceService _experienceService;

    public ExperienceController(IExperienceService experienceService) =>
        _experienceService = experienceService;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var items = await _experienceService.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<ExperienceDto>>.Ok(items));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _experienceService.GetByIdAsync(id);
        if (item is null)
            throw new NotFoundException($"Experience with ID {id} not found.");

        return Ok(ApiResponse<ExperienceDto>.Ok(item));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateExperienceDto dto)
    {
        var item = await _experienceService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = item.Id },
            ApiResponse<ExperienceDto>.Ok(item, "Experience created successfully."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateExperienceDto dto)
    {
        var item = await _experienceService.UpdateAsync(id, dto);
        if (item is null)
            throw new NotFoundException($"Experience with ID {id} not found.");

        return Ok(ApiResponse<ExperienceDto>.Ok(item, "Experience updated successfully."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _experienceService.DeleteAsync(id);
        if (!deleted)
            throw new NotFoundException($"Experience with ID {id} not found.");

        return Ok(ApiResponse.Ok("Experience deleted successfully."));
    }
}
