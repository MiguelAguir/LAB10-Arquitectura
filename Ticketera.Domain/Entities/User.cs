namespace Ticketera.Domain.Entities
{
    public class User
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<UserRole> UserRoles { get; set; } = new();
        public List<Ticket> Tickets { get; set; } = new();
        public List<Response> Responses { get; set; } = new();
    }
}