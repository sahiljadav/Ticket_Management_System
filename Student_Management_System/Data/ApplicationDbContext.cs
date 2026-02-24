using Microsoft.EntityFrameworkCore;
using Ticket_Management_Project.Models;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<TicketComment> TicketComments { get; set; }
    public DbSet<TicketStatusLog> TicketStatusLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        
        modelBuilder.Entity<Role>()
            .Property(r => r.Name)
            .HasConversion<string>();

        modelBuilder.Entity<Role>()
            .HasIndex(r => r.Name)
            .IsUnique();

        
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        
        modelBuilder.Entity<Ticket>()
            .Property(t => t.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Ticket>()
            .Property(t => t.Priority)
            .HasConversion<string>();

        
        modelBuilder.Entity<TicketStatusLog>()
            .Property(l => l.OldStatus)
            .HasConversion<string>();

        modelBuilder.Entity<TicketStatusLog>()
            .Property(l => l.NewStatus)
            .HasConversion<string>();

        
        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.CreatedBy)
            .WithMany(u => u.CreatedTickets)
            .HasForeignKey(t => t.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.AssignedTo)
            .WithMany(u => u.AssignedTickets)
            .HasForeignKey(t => t.AssignedToId)
            .OnDelete(DeleteBehavior.Restrict);

        
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = RoleName.MANAGER },
            new Role { Id = 2, Name = RoleName.SUPPORT },
            new Role { Id = 3, Name = RoleName.USER }
        );

        
        modelBuilder.Entity<User>().HasData(
            new User 
            { 
                Id = 1, 
                Name = "System Manager", 
                Email = "manager@tickets.com", 
                PasswordHash = "$2a$11$9Qg.5c/neICSzX.c2G0HnujqiIRQivDupHWl0c8807fASDua.ykiC", // Admin123!
                RoleId = 1,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
