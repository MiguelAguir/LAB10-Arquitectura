using Ticketera.Domain.Entities;
using Ticketera.Domain.Interfaces;
using Ticketera.Infrastructure.Data;
using Ticketera.Infrastructure.Repositories;

namespace Ticketera.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IUserRepository Users { get; }
        public ITicketRepository Tickets { get; }
        public IRepository<Role> Roles { get; }           // ← IMPLEMENTADO
        public IRepository<UserRole> UserRoles { get; }   // ← IMPLEMENTADO

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Users = new UserRepository(_context);
            Tickets = new TicketRepository(_context);
            Roles = new RepositoryBase<Role>(_context);           // ← Usamos RepositoryBase
            UserRoles = new RepositoryBase<UserRole>(_context);   // ← Usamos RepositoryBase
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}