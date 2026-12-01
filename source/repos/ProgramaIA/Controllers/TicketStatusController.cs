using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgramaIA.Data;
using ProgramaIA.Models;

namespace ProgramaIA.Controllers;

[Authorize(Roles = "Admin")]
public class TicketStatusController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.TicketStatus.OrderBy(x => x.Name).ToListAsync());
    public IActionResult Create() => View(new TicketStatus());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketStatus model)
    {
        if (!ModelState.IsValid) return View(model);
        db.TicketStatus.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string id) => View(await db.TicketStatus.FindAsync(id));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, TicketStatus model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);
        model.UpdatedAt = DateTime.UtcNow;
        db.Update(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var status = await db.TicketStatus.FindAsync(id);
        if (status is not null) { db.Remove(status); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
