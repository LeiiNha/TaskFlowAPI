using Microsoft.EntityFrameworkCore;
using TaskFlowAPI.src.Domain.Entities;

namespace TaskFlowAPI.src.Infrastructure.Data
{
    public class AppDBContext: DbContext
    {
        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
    }
}
