using HelloApi.Models;

namespace HelloApi.Services;

public interface IMessageService
{
    Task<List<Message>> GetAllAsync();
    Task<Message?> GetAsync(int id);
    Task<Message> CreateAsync(string text);
    Task<Message?> UpdateAsync(int id, string text);
    Task<bool> DeleteAsync(int id);
}
