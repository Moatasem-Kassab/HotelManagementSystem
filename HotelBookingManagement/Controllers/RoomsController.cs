using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Controllers;

public class RoomsController : Controller
{
    private readonly ApplicationDbContext _context;

    public RoomsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Rooms
    public async Task<IActionResult> Index(string? search)
    {
        await UpdateRoomAvailabilityAsync();

        var query = _context.Rooms.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r => r.Number.Contains(search) || r.Type.Contains(search));
        }

        var rooms = await query.OrderBy(r => r.Number).ToListAsync();
        ViewBag.Search = search;
        return View(rooms);
    }

    // GET: Rooms/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Rooms/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Room room)
    {
        if (!ModelState.IsValid)
        {
            return View(room);
        }

        room.Availability = "Available";
        _context.Add(room);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Rooms/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return NotFound();

        return View(room);
    }

    // POST: Rooms/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Room room)
    {
        if (id != room.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            return View(room);
        }

        _context.Update(room);
        await _context.SaveChangesAsync();
        await UpdateRoomAvailabilityAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Rooms/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var room = await _context.Rooms.FirstOrDefaultAsync(m => m.Id == id);
        if (room == null) return NotFound();

        return View(room);
    }

    // POST: Rooms/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room != null)
        {
            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task UpdateRoomAvailabilityAsync()
    {
        var today = DateTime.UtcNow.Date;
        var bookings = await _context.Bookings
            .Where(b => b.Status == "Confirmed" && b.CheckOut.Date > today)
            .ToListAsync();

        var rooms = await _context.Rooms.ToListAsync();
        foreach (var room in rooms)
        {
            var hasFutureBooking = bookings.Any(b => b.RoomId == room.Id);
            room.Availability = hasFutureBooking ? "Occupied" : "Available";
        }

        await _context.SaveChangesAsync();
    }
}

