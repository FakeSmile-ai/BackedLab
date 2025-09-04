using HelloApi.Models;

namespace HelloApi.Repositories;

public interface IMessageRepository
{
    Task<List<Message>> GetAllAsync();
    Task<Message?> GetByIdAsync(int id);
    Task<Message> AddAsync(Message m);
    Task<Message?> UpdateAsync(int id, string text);
    Task<bool> DeleteAsync(int id);
}
