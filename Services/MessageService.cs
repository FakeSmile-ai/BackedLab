using HelloApi.Models;
using HelloApi.Repositories;

namespace HelloApi.Services;

public class MessageService(IMessageRepository repo) : IMessageService
{
    public Task<List<Message>> GetAllAsync() => repo.GetAllAsync();
    public Task<Message?> GetAsync(int id) => repo.GetByIdAsync(id);
    public Task<Message> CreateAsync(string text) =>
        repo.AddAsync(new Message { MessageText = text });
    public Task<Message?> UpdateAsync(int id, string text) => repo.UpdateAsync(id, text);
    public Task<bool> DeleteAsync(int id) => repo.DeleteAsync(id);
}
