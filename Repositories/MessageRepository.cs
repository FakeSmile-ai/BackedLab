using HelloApi.Data;
using HelloApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloApi.Repositories;

public class MessageRepository(AppDbContext db) : IMessageRepository
{
    public Task<List<Message>> GetAllAsync() =>
        db.Messages.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();

    public Task<Message?> GetByIdAsync(int id) =>
        db.Messages.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Message> AddAsync(Message m)
    {
        db.Messages.Add(m);
        await db.SaveChangesAsync();
        return m;
    }

    public async Task<Message?> UpdateAsync(int id, string text)
    {
        var m = await db.Messages.FirstOrDefaultAsync(x => x.Id == id);
        if (m is null) return null;
        m.MessageText = text;
        m.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return m;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var m = await db.Messages.FirstOrDefaultAsync(x => x.Id == id);
        if (m is null) return false;
        db.Messages.Remove(m);
        await db.SaveChangesAsync();
        return true;
    }
}
