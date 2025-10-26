using Microsoft.EntityFrameworkCore;
using Ticketera.Domain.Entities;
using Ticketera.Domain.Interfaces;
using Ticketera.Infrastructure.Data;

namespace Ticketera.Infrastructure.Repositories
{
    public class UserRepository : RepositoryBase<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }
    }
    public class RoleRepository : RepositoryBase<Role>, IRoleRepository
    {
        public RoleRepository(AppDbContext context) : base(context) { }

        public async Task<Role?> GetByNameAsync(string name)
            => await _context.Set<Role>().FirstOrDefaultAsync(r => r.RoleName == name);
    }
}