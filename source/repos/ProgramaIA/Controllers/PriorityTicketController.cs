using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgramaIA.Data;
using ProgramaIA.Models;

namespace ProgramaIA.Controllers;

[Authorize(Roles = "Admin")]
public class PriorityTicketController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.PriorityTicket.OrderBy(x => x.Name).ToListAsync());
    public IActionResult Create() => View(new PriorityTicket());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PriorityTicket model)
    {
        if (!ModelState.IsValid) return View(model);
        db.PriorityTicket.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id) => View(await db.PriorityTicket.FindAsync(id));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PriorityTicket model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);
        model.UpdatedAt = DateTime.UtcNow;
        db.Update(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var priority = await db.PriorityTicket.FindAsync(id);
        if (priority is not null) { db.Remove(priority); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
