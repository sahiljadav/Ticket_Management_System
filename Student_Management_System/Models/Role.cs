using System.ComponentModel.DataAnnotations;

namespace Ticket_Management_Project.Models;

public class Role
{
    public int Id { get; set; }
    
    [Required]
    public RoleName Name { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}
