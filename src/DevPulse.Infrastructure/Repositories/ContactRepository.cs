using DevPulse.Core.Entities;
using DevPulse.Core.Interfaces;
using DevPulse.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DevPulse.Infrastructure.Repositories;

public class ContactRepository : IContactRepository
{
    private readonly ApplicationDbContext _context;

    public ContactRepository(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<ContactMessage>> GetAllAsync(bool unreadOnly = false)
    {
        var query = _context.ContactMessages.AsQueryable();

        if (unreadOnly)
            query = query.Where(c => !c.IsRead);

        return await query
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<ContactMessage?> GetByIdAsync(int id) =>
        await _context.ContactMessages.FindAsync(id);

    public async Task<ContactMessage> CreateAsync(ContactMessage message)
    {
        _context.ContactMessages.Add(message);
        await _context.SaveChangesAsync();
        return message;
    }

    public async Task<ContactMessage?> MarkAsReadAsync(int id)
    {
        var message = await _context.ContactMessages.FindAsync(id);
        if (message is null) return null;

        message.IsRead = true;
        message.ReadAt = DateTime.UtcNow;
        message.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return message;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var message = await _context.ContactMessages.FindAsync(id);
        if (message is null) return false;

        _context.ContactMessages.Remove(message);
        await _context.SaveChangesAsync();
        return true;
    }
}
