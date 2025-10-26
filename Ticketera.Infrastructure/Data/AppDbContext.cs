using Microsoft.EntityFrameworkCore;
using Ticketera.Domain.Entities;

namespace Ticketera.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Response> Responses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // === USER ===
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");

                entity.HasKey(e => e.UserId);

                entity.Property(e => e.UserId)
                      .HasColumnName("user_id")
                      .HasColumnType("char(36)")
                      .ValueGeneratedNever(); // GUID se genera en C#

                entity.Property(e => e.Username)
                      .HasColumnName("username")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.PasswordHash)
                      .HasColumnName("password_hash")
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(e => e.Email)
                      .HasColumnName("email")
                      .HasMaxLength(150);

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // === ROLE ===
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("roles");

                entity.HasKey(e => e.RoleId);

                entity.Property(e => e.RoleId)
                      .HasColumnName("role_id")
                      .HasColumnType("char(36)")
                      .ValueGeneratedNever();

                entity.Property(e => e.RoleName)
                      .HasColumnName("role_name")
                      .HasMaxLength(50)
                      .IsRequired();
            });

            // === USERROLE ===
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("user_roles");

                entity.HasKey(ur => new { ur.UserId, ur.RoleId });

                entity.Property(ur => ur.UserId)
                      .HasColumnName("user_id")
                      .HasColumnType("char(36)");

                entity.Property(ur => ur.RoleId)
                      .HasColumnName("role_id")
                      .HasColumnType("char(36)");

                entity.Property(ur => ur.AssignedAt)
                      .HasColumnName("assigned_at")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // === TICKET ===
            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.ToTable("tickets");

                entity.HasKey(e => e.TicketId);

                entity.Property(e => e.TicketId)
                      .HasColumnName("ticket_id")
                      .HasColumnType("char(36)")
                      .ValueGeneratedNever();

                entity.Property(e => e.UserId)
                      .HasColumnName("user_id")
                      .HasColumnType("char(36)");

                entity.Property(e => e.Title)
                      .HasColumnName("title")
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(e => e.Description)
                      .HasColumnName("description");

                entity.Property(e => e.Status)
                      .HasColumnName("status")
                      .HasConversion<string>();

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.ClosedAt)
                      .HasColumnName("closed_at");
            });

            // === RESPONSE ===
            modelBuilder.Entity<Response>(entity =>
            {
                entity.ToTable("responses");

                entity.HasKey(e => e.ResponseId);

                entity.Property(e => e.ResponseId)
                      .HasColumnName("response_id")
                      .HasColumnType("char(36)")
                      .ValueGeneratedNever();

                entity.Property(e => e.TicketId)
                      .HasColumnName("ticket_id")
                      .HasColumnType("char(36)");

                entity.Property(e => e.ResponderId)
                      .HasColumnName("responder_id")
                      .HasColumnType("char(36)");

                entity.Property(e => e.Message)
                      .HasColumnName("message")
                      .IsRequired();

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}