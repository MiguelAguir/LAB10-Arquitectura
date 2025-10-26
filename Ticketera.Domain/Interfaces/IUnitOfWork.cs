using Ticketera.Domain.Entities;

namespace Ticketera.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        ITicketRepository Tickets { get; }
        IRepository<Role> Roles { get; }           // ← NUEVO
        IRepository<UserRole> UserRoles { get; }   // ← NUEVO

        Task<int> SaveChangesAsync();
    }
}