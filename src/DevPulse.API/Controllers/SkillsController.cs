using DevPulse.Core.DTOs;
using DevPulse.Core.Exceptions;
using DevPulse.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPulse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly ISkillService _skillService;

    public SkillsController(ISkillService skillService) => _skillService = skillService;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] string? category = null)
    {
        var skills = await _skillService.GetAllAsync(category);
        return Ok(ApiResponse<IEnumerable<SkillDto>>.Ok(skills));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var skill = await _skillService.GetByIdAsync(id);
        if (skill is null)
            throw new NotFoundException($"Skill with ID {id} not found.");

        return Ok(ApiResponse<SkillDto>.Ok(skill));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateSkillDto dto)
    {
        var skill = await _skillService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = skill.Id },
            ApiResponse<SkillDto>.Ok(skill, "Skill created successfully."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSkillDto dto)
    {
        var skill = await _skillService.UpdateAsync(id, dto);
        if (skill is null)
            throw new NotFoundException($"Skill with ID {id} not found.");

        return Ok(ApiResponse<SkillDto>.Ok(skill, "Skill updated successfully."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _skillService.DeleteAsync(id);
        if (!deleted)
            throw new NotFoundException($"Skill with ID {id} not found.");

        return Ok(ApiResponse.Ok("Skill deleted successfully."));
    }
}
