using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ticket_Management_Project.Models;

public class User
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public int RoleId { get; set; }
    
    [ForeignKey("RoleId")]
    public Role Role { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    
    [InverseProperty("CreatedBy")]
    public ICollection<Ticket> CreatedTickets { get; set; } = new List<Ticket>();

    [InverseProperty("AssignedTo")]
    public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
}
