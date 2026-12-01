using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgramaIA.Data;
using ProgramaIA.Models;
using ProgramaIA.ViewModels;

namespace ProgramaIA.Controllers;

[Authorize]
public class TicketController(AppDbContext db) : Controller
{
    private string? UserId => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

    [Authorize(Roles = "User")]
    public async Task<IActionResult> MyTickets() => View(await db.Tickets.Include(x => x.Status).Include(x => x.Priority).Where(x => x.CreatedById == UserId).OrderByDescending(x => x.CreatedAT).ToListAsync());

    [Authorize(Roles = "User"), HttpGet]
    public IActionResult CreateUserTicket() => View(new CreateUserTicketViewModel());

    [Authorize(Roles = "User"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUserTicket(CreateUserTicketViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        db.Tickets.Add(new Ticket { TicketNumber = $"T-{DateTime.UtcNow:yyyyMMddHHmmssfff}", Title = model.Title, Description = model.Description, CreatedById = UserId });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(MyTickets));
    }

    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> Index() => View(await db.Tickets.Include(x => x.Status).Include(x => x.Priority).Include(x => x.CreatedBy).Include(x => x.AssignedTo).Where(x => User.IsInRole("Admin") || x.CreatedById == UserId).OrderByDescending(x => x.CreatedAT).ToListAsync());

    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> Details(int id)
    {
        var ticket = await db.Tickets.Include(x => x.Status).Include(x => x.Priority).Include(x => x.CreatedBy).Include(x => x.AssignedTo).FirstOrDefaultAsync(x => x.Id == id && (User.IsInRole("Admin") || x.CreatedById == UserId));
        return ticket is null ? NotFound() : View(ticket);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Statuses = await db.TicketStatus.ToListAsync();
        ViewBag.Priorities = await db.PriorityTicket.ToListAsync();
        return View(new Ticket());
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ticket model)
    {
        if (!ModelState.IsValid) return View(model);
        model.TicketNumber = string.IsNullOrWhiteSpace(model.TicketNumber) ? $"T-{DateTime.UtcNow:yyyyMMddHHmmssfff}" : model.TicketNumber;
        db.Tickets.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();
        ViewBag.Statuses = await db.TicketStatus.ToListAsync();
        ViewBag.Priorities = await db.PriorityTicket.ToListAsync();
        return View(ticket);
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Ticket model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);
        model.UpdateAT = DateTime.UtcNow;
        db.Update(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is not null) { db.Remove(ticket); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
