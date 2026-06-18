using DevPulse.Core.DTOs;
using DevPulse.Core.Exceptions;
using DevPulse.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPulse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IContactService _contactService;
    private readonly IRealtimeNotifier _realtimeNotifier;

    public ContactController(
        IContactService contactService,
        IRealtimeNotifier realtimeNotifier)
    {
        _contactService = contactService;
        _realtimeNotifier = realtimeNotifier;
    }

    /// <summary>Submit contact form (public, rate-limited).</summary>
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Submit([FromBody] CreateContactMessageDto dto)
    {
        var message = await _contactService.SubmitAsync(dto);
        await _realtimeNotifier.NotifyNewContactMessageAsync(message);
        return Ok(ApiResponse<ContactMessageDto>.Ok(message, "Message sent successfully."));
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll([FromQuery] bool unreadOnly = false)
    {
        var messages = await _contactService.GetAllAsync(unreadOnly);
        return Ok(ApiResponse<IEnumerable<ContactMessageDto>>.Ok(messages));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetById(int id)
    {
        var message = await _contactService.GetByIdAsync(id);
        if (message is null)
            throw new NotFoundException($"Contact message with ID {id} not found.");

        return Ok(ApiResponse<ContactMessageDto>.Ok(message));
    }

    [HttpPatch("{id:int}/read")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var message = await _contactService.MarkAsReadAsync(id);
        if (message is null)
            throw new NotFoundException($"Contact message with ID {id} not found.");

        return Ok(ApiResponse<ContactMessageDto>.Ok(message, "Message marked as read."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _contactService.DeleteAsync(id);
        if (!deleted)
            throw new NotFoundException($"Contact message with ID {id} not found.");

        return Ok(ApiResponse.Ok("Message deleted successfully."));
    }
}
