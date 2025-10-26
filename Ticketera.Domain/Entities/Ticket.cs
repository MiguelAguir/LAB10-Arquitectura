namespace Ticketera.Domain.Entities
{
    public class Ticket
    {
        public Guid TicketId { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "abierto";
        public DateTime CreatedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public List<Response> Responses { get; set; } = new();
    }
}