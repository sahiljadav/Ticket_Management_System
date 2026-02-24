using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticket_Management_Project.Models;
using System.Security.Claims;

namespace Ticket_Management_Project.Controllers;


[ApiController]
[Route("tickets")]
[Authorize] 
public class TicketsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TicketsController(ApplicationDbContext context)
    {
        _context = context;
    }

    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role);

        IQueryable<Ticket> query = _context.Tickets
            .Include(t => t.CreatedBy)
            .Include(t => t.AssignedTo);

        
        if (role == RoleName.SUPPORT.ToString())
        {
            query = query.Where(t => t.AssignedToId == userId);
        }
        
        else if (role == RoleName.USER.ToString())
        {
            query = query.Where(t => t.CreatedById == userId);
        }
        

        var tickets = await query
            .Select(t => new
            {
                t.Id,
                t.Title,
                t.Status,
                t.Priority,
                CreatedBy = t.CreatedBy.Name,
                AssignedTo = t.AssignedTo != null ? t.AssignedTo.Name : "Unassigned",
                t.CreatedAt
            })
            .ToListAsync();

        return Ok(tickets);
    }

    
    [HttpPost]
    [Authorize(Roles = "USER,MANAGER")]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Status = TicketStatus.OPEN, 
            CreatedById = userId
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Ticket created successfully", ticketId = ticket.Id });
    }

    
    [HttpPatch("{id}/assign")]
    [Authorize(Roles = "SUPPORT,MANAGER")]
    public async Task<IActionResult> Assign(int id, [FromBody] AssignTicketRequest request)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        var assignee = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == request.AssignedToId);

       
        if (assignee == null || assignee.Role.Name == RoleName.USER)
        {
            return BadRequest(new { message = "Tickets cannot be assigned to users with role USER." });
        }

        ticket.AssignedToId = request.AssignedToId;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Ticket assigned successfully" });
    }

    
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "SUPPORT,MANAGER")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

       
        if (!IsValidTransition(ticket.Status, request.NewStatus))
        {
            return BadRequest(new { message = $"Invalid status transition from {ticket.Status} to {request.NewStatus}" });
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        
        var log = new TicketStatusLog
        {
            TicketId = id,
            OldStatus = ticket.Status,
            NewStatus = request.NewStatus,
            ChangedById = userId,
            ChangedAt = DateTime.UtcNow
        };

        ticket.Status = request.NewStatus;
        _context.TicketStatusLogs.Add(log);
        
        await _context.SaveChangesAsync();

        return Ok(new { message = "Status updated successfully" });
    }

    
    [HttpDelete("{id}")]
    [Authorize(Roles = "MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Ticket deleted successfully" });
    }

    
    private bool IsValidTransition(TicketStatus current, TicketStatus next)
    {
        return (current, next) switch
        {
            (TicketStatus.OPEN, TicketStatus.IN_PROGRESS) => true,
            (TicketStatus.IN_PROGRESS, TicketStatus.RESOLVED) => true,
            (TicketStatus.RESOLVED, TicketStatus.CLOSED) => true,
            _ => false
        };
    }
}


public class CreateTicketRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketPriority Priority { get; set; }
}

public class AssignTicketRequest
{
    public int AssignedToId { get; set; }
}

public class UpdateStatusRequest
{
    public TicketStatus NewStatus { get; set; }
}
