using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgramaIA.Data;
using ProgramaIA.DTOs.Tickets;
using ProgramaIA.Models;

namespace ProgramaIA.Controllers.Api;

[ApiController, Route("api/tickets"), Authorize]
public class TicketsController(AppDbContext db) : ControllerBase
{
    private string? UserId => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

    private static TicketResponse Map(Ticket x) => new()
    {
        Id = x.Id, TicketNumber = x.TicketNumber, Title = x.Title, Description = x.Description,
        StatusId = x.StatusId, StatusName = x.Status?.Name, PriorityId = x.PriorityId,
        PriorityName = x.Priority?.Name, CreatedAt = x.CreatedAT, DueDate = x.DueDate
    };

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        if (UserId is null) return Unauthorized();
        var tickets = await db.Tickets.Include(x => x.Status).Include(x => x.Priority)
            .Where(x => x.CreatedById == UserId).OrderByDescending(x => x.CreatedAT).ToListAsync();
        return Ok(tickets.Select(Map));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        if (UserId is null) return Unauthorized();
        var ticket = await db.Tickets.Include(x => x.Status).Include(x => x.Priority)
            .FirstOrDefaultAsync(x => x.Id == id && x.CreatedById == UserId);
        return ticket is null ? NotFound() : Ok(Map(ticket));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTicketRequest request)
    {
        if (UserId is null) return Unauthorized();
        var ticket = new Ticket
        {
            TicketNumber = $"T-{DateTime.UtcNow:yyyyMMddHHmmssfff}", Title = request.Title,
            Description = request.Description, StatusId = request.StatusId,
            PriorityId = request.PriorityId, DueDate = request.DueDate, CreatedById = UserId
        };
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = ticket.Id }, Map(ticket));
    }
}
