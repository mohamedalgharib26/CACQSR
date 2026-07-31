using CACQSR.DOMAIN.Entities;
using Microsoft.EntityFrameworkCore;

namespace CACQSR.APPLACTION.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<Todo> Todos { get; set; }
        DbSet<User> Users { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}