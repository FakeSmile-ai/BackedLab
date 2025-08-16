using MessageApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MessageApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Message> Messages => Set<Message>();
}
