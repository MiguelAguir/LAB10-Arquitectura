using Microsoft.EntityFrameworkCore;
using Ticketera.Domain.Entities;
using Ticketera.Domain.Interfaces;
using Ticketera.Infrastructure.Data;

namespace Ticketera.Infrastructure.Repositories
{
    public class TicketRepository : RepositoryBase<Ticket>, ITicketRepository
    {
        public TicketRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Ticket>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Tickets.Where(t => t.UserId == userId).ToListAsync();
        }
    }
}