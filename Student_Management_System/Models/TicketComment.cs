using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ticket_Management_Project.Models;

public class TicketComment
{
    public int Id { get; set; }

    public int TicketId { get; set; }
    
    [ForeignKey("TicketId")]
    public Ticket Ticket { get; set; } = null!;

    public int UserId { get; set; }
    
    [ForeignKey("UserId")]
    public User User { get; set; } = null!;

    [Required]
    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
