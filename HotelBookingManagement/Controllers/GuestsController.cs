using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Controllers;

public class GuestsController : Controller
{
    private readonly ApplicationDbContext _context;

    public GuestsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Guests
    public async Task<IActionResult> Index()
    {
        var guests = await _context.Guests
            .OrderByDescending(g => g.Id)
            .ToListAsync();
        return View(guests);
    }

    // GET: Guests/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Guests/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guest guest)
    {
        if (!ModelState.IsValid)
        {
            return View(guest);
        }

        _context.Add(guest);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Guests/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var guest = await _context.Guests.FindAsync(id);
        if (guest == null) return NotFound();

        return View(guest);
    }

    // POST: Guests/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Guest guest)
    {
        if (id != guest.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            return View(guest);
        }

        _context.Update(guest);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Guests/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var guest = await _context.Guests.FirstOrDefaultAsync(m => m.Id == id);
        if (guest == null) return NotFound();

        return View(guest);
    }

    // POST: Guests/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest != null)
        {
            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

