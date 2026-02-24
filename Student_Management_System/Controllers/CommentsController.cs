using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticket_Management_Project.Models;
using System.Security.Claims;

namespace Ticket_Management_Project.Controllers;


[ApiController]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CommentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    
    [HttpGet("tickets/{ticketId}/comments")]
    public async Task<IActionResult> GetComments(int ticketId)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Comments)
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role);

        
        if (role == RoleName.USER.ToString() && ticket.CreatedById != userId) return Forbid();
        
        
        if (role == RoleName.SUPPORT.ToString() && ticket.AssignedToId != userId && role != RoleName.MANAGER.ToString())
        {
             return Forbid();
        }

        var comments = ticket.Comments.Select(c => new
        {
            c.Id,
            c.Comment,
            UserName = c.User.Name,
            c.CreatedAt
        });

        return Ok(comments);
    }

    
    [HttpPost("tickets/{ticketId}/comments")]
    public async Task<IActionResult> AddComment(int ticketId, [FromBody] CommentRequest request)
    {
        var ticket = await _context.Tickets.FindAsync(ticketId);
        if (ticket == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role);

        
        if (role == RoleName.USER.ToString() && ticket.CreatedById != userId) return Forbid();
        if (role == RoleName.SUPPORT.ToString() && ticket.AssignedToId != userId) return Forbid();

        var comment = new TicketComment
        {
            TicketId = ticketId,
            UserId = userId,
            Comment = request.Comment
        };

        _context.TicketComments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Comment added successfully" });
    }

    
    [HttpPatch("comments/{id}")]
    public async Task<IActionResult> UpdateComment(int id, [FromBody] CommentRequest request)
    {
        var comment = await _context.TicketComments.FindAsync(id);
        if (comment == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role);

        
        if (comment.UserId != userId && role != RoleName.MANAGER.ToString())
        {
            return Forbid();
        }

        comment.Comment = request.Comment;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Comment updated successfully" });
    }

    
    [HttpDelete("comments/{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var comment = await _context.TicketComments.FindAsync(id);
        if (comment == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role);

        
        if (comment.UserId != userId && role != RoleName.MANAGER.ToString())
        {
            return Forbid();
        }

        _context.TicketComments.Remove(comment);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Comment deleted successfully" });
    }
}


public class CommentRequest
{
    public string Comment { get; set; } = string.Empty;
}
