using Ticketera.Application.DTOs;

namespace Ticketera.Application.Services
{
    public interface ITicketService
    {
        Task<TicketDto> CreateTicketAsync(TicketDto ticketDto);
        Task<TicketDto> GetTicketByIdAsync(Guid id);
        Task<IEnumerable<TicketDto>> GetTicketsByUserIdAsync(Guid userId);
        Task<TicketDto> UpdateTicketStatusAsync(Guid ticketId, string newStatus);
        Task DeleteTicketAsync(Guid ticketId);
    }
}