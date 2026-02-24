using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ticket_Management_Project.Models;

public class Ticket
{
    public int Id { get; set; }

    [Required]
    [MinLength(5)]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(10)]
    public string Description { get; set; } = string.Empty;

    public TicketStatus Status { get; set; } = TicketStatus.OPEN;

    public TicketPriority Priority { get; set; } = TicketPriority.MEDIUM;

    public int CreatedById { get; set; }
    
    [ForeignKey("CreatedById")]
    public User CreatedBy { get; set; } = null!;

    public int? AssignedToId { get; set; }
    
    [ForeignKey("AssignedToId")]
    public User? AssignedTo { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
    public ICollection<TicketStatusLog> StatusLogs { get; set; } = new List<TicketStatusLog>();
}
