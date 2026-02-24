using System.ComponentModel.DataAnnotations.Schema;

namespace Ticket_Management_Project.Models;

public class TicketStatusLog
{
    public int Id { get; set; }

    public int TicketId { get; set; }
    
    [ForeignKey("TicketId")]
    public Ticket Ticket { get; set; } = null!;

    public TicketStatus OldStatus { get; set; }
    public TicketStatus NewStatus { get; set; }

    public int ChangedById { get; set; }
    
    [ForeignKey("ChangedById")]
    public User ChangedBy { get; set; } = null!;

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
