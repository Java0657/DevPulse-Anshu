using System.Net.Mail;
using DevPulse.Core.DTOs;
using DevPulse.Core.Entities;
using DevPulse.Core.Exceptions;
using DevPulse.Core.Interfaces;

namespace DevPulse.Infrastructure.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository _repository;

    public ContactService(IContactRepository repository) => _repository = repository;

    public async Task<IEnumerable<ContactMessageDto>> GetAllAsync(bool unreadOnly = false)
    {
        var messages = await _repository.GetAllAsync(unreadOnly);
        return messages.Select(MapToDto);
    }

    public async Task<ContactMessageDto?> GetByIdAsync(int id)
    {
        var message = await _repository.GetByIdAsync(id);
        return message is null ? null : MapToDto(message);
    }

    public async Task<ContactMessageDto> SubmitAsync(CreateContactMessageDto dto)
    {
        Validate(dto.Name, dto.Email, dto.Subject, dto.Message);

        var message = new ContactMessage
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            Subject = dto.Subject.Trim(),
            Message = dto.Message.Trim(),
            IsRead = false
        };

        var created = await _repository.CreateAsync(message);
        return MapToDto(created);
    }

    public async Task<ContactMessageDto?> MarkAsReadAsync(int id)
    {
        var message = await _repository.MarkAsReadAsync(id);
        return message is null ? null : MapToDto(message);
    }

    public async Task<bool> DeleteAsync(int id) => await _repository.DeleteAsync(id);

    private static void Validate(string name, string email, string subject, string message)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(name))
            errors.Add("Name is required.");
        if (string.IsNullOrWhiteSpace(email))
            errors.Add("Email is required.");
        else if (!MailAddress.TryCreate(email, out _))
            errors.Add("Email format is invalid.");
        if (string.IsNullOrWhiteSpace(subject))
            errors.Add("Subject is required.");
        if (string.IsNullOrWhiteSpace(message))
            errors.Add("Message is required.");
        if (message.Length > 2000)
            errors.Add("Message cannot exceed 2000 characters.");

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static ContactMessageDto MapToDto(ContactMessage message) => new()
    {
        Id = message.Id,
        Name = message.Name,
        Email = message.Email,
        Subject = message.Subject,
        Message = message.Message,
        IsRead = message.IsRead,
        ReadAt = message.ReadAt,
        CreatedAt = message.CreatedAt
    };
}
