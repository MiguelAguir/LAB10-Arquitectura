using Ticketera.Domain.Entities;

namespace Ticketera.Domain.Interfaces
{
    public interface ITicketRepository : IRepository<Ticket>
    {
        Task<IEnumerable<Ticket>> GetByUserIdAsync(Guid userId);
    }
}