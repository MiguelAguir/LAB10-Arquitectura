namespace Ticketera.Domain.Entities
{
    public class Response
    {
        public Guid ResponseId { get; set; }
        public Guid TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;
        public Guid ResponderId { get; set; }
        public User Responder { get; set; } = null!;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}