using Ticketera.Application.DTOs;
using Ticketera.Domain.Entities;
using Ticketera.Domain.Interfaces;
namespace Ticketera.Application.Services
{
    public class TicketService : ITicketService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TicketService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }
        public async Task<TicketDto> CreateTicketAsync(TicketDto ticketDto)
        {
            if (ticketDto == null)
                throw new ArgumentException("El ticket no puede ser nulo.", nameof(ticketDto));
            if (string.IsNullOrWhiteSpace(ticketDto.Title))
                throw new ArgumentException("El título del ticket es obligatorio.", nameof(ticketDto.Title));
            if (ticketDto.UserId == Guid.Empty)
                throw new ArgumentException("El ID del usuario es obligatorio.", nameof(ticketDto.UserId));
            var userExists = await _unitOfWork.Users.GetByIdAsync(ticketDto.UserId);
            var ticket = new Ticket
            {
                TicketId = Guid.NewGuid(),
                UserId = ticketDto.UserId,
                Title = ticketDto.Title.Trim(),
                Description = ticketDto.Description?.Trim(),
                Status = "abierto",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Tickets.AddAsync(ticket);
            await _unitOfWork.SaveChangesAsync();
            return new TicketDto
            {
                TicketId = ticket.TicketId,
                UserId = ticket.UserId,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                CreatedAt = ticket.CreatedAt,
                ClosedAt = ticket.ClosedAt
            };
        }
        public async Task<TicketDto> GetTicketByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("El ID del ticket no puede estar vacío.", nameof(id));
            var ticket = await _unitOfWork.Tickets.GetByIdAsync(id);
            return new TicketDto
            {
                TicketId = ticket.TicketId,
                UserId = ticket.UserId,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                CreatedAt = ticket.CreatedAt,
                ClosedAt = ticket.ClosedAt
            };
        }
        public async Task<IEnumerable<TicketDto>> GetTicketsByUserIdAsync(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("El ID del usuario no puede estar vacío.", nameof(userId));

            var tickets = await _unitOfWork.Tickets.GetByUserIdAsync(userId);

            return tickets.Select(t => new TicketDto
            {
                TicketId = t.TicketId,
                UserId = t.UserId,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                CreatedAt = t.CreatedAt,
                ClosedAt = t.ClosedAt
            }).OrderByDescending(t => t.CreatedAt);
        }
        public async Task<TicketDto> UpdateTicketStatusAsync(Guid ticketId, string newStatus)
        {
            var ticket = await _unitOfWork.Tickets.GetByIdAsync(ticketId);

            var validStatuses = new[] { "abierto", "en_proceso", "cerrado" };
            if (!validStatuses.Contains(newStatus.ToLower()))
                throw new ArgumentException("Estado no válido. Use: abierto, en_proceso, cerrado.", nameof(newStatus));

            ticket.Status = newStatus.ToLower();
            if (newStatus == "cerrado")
                ticket.ClosedAt = DateTime.UtcNow;

            await _unitOfWork.Tickets.UpdateAsync(ticket);
            await _unitOfWork.SaveChangesAsync();

            return new TicketDto
            {
                TicketId = ticket.TicketId,
                UserId = ticket.UserId,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                CreatedAt = ticket.CreatedAt,
                ClosedAt = ticket.ClosedAt
            };
        }
        public async Task DeleteTicketAsync(Guid ticketId)
        {
            await _unitOfWork.Tickets.DeleteAsync(ticketId);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}