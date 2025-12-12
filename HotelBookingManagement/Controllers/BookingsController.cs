using System.Globalization;
using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;

namespace HotelBookingManagement.Controllers;

public class BookingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public BookingsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Bookings
    public async Task<IActionResult> Index()
    {
        var bookings = await _context.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Room)
            .OrderByDescending(b => b.CheckIn)
            .ToListAsync();

        ViewBag.GuestOptions = await _context.Guests
            .OrderBy(g => g.Name)
            .Select(g => new SelectListItem { Value = g.Id.ToString(), Text = g.Name })
            .ToListAsync();

        ViewBag.RoomOptions = await _context.Rooms
            .OrderBy(r => r.Number)
            .Select(r => new SelectListItem { Value = r.Id.ToString(), Text = $"{r.Number} ({r.Type})" })
            .ToListAsync();

        return View(bookings);
    }

    // GET: Bookings/Create
    public async Task<IActionResult> Create()
    {
        var vm = await BuildViewModel();
        vm.CheckIn = DateTime.Today;
        vm.CheckOut = DateTime.Today.AddDays(1);
        return View(vm);
    }

    // POST: Bookings/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingViewModel vm)
    {
        vm.Status = "Confirmed"; // enforce confirmed on create

        if (!await ValidateBookingAsync(vm))
        {
            vm = await BuildViewModel(vm);
            return View(vm);
        }

        var booking = new Booking
        {
            GuestId = vm.GuestId,
            RoomId = vm.RoomId,
            CheckIn = vm.CheckIn,
            CheckOut = vm.CheckOut,
            Status = "Confirmed"
        };

        _context.Add(booking);
        await _context.SaveChangesAsync();
        await UpdateRoomAvailabilityAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Bookings/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return NotFound();

        var vm = await BuildViewModel(new BookingViewModel
        {
            Id = booking.Id,
            GuestId = booking.GuestId,
            RoomId = booking.RoomId,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            Status = booking.Status
        });

        return View(vm);
    }

    // POST: Bookings/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookingViewModel vm)
    {
        if (id != vm.Id) return NotFound();

        if (!await ValidateBookingAsync(vm, id))
        {
            vm = await BuildViewModel(vm);
            return View(vm);
        }

        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return NotFound();

        booking.GuestId = vm.GuestId;
        booking.RoomId = vm.RoomId;
        booking.CheckIn = vm.CheckIn;
        booking.CheckOut = vm.CheckOut;
        booking.Status = vm.Status;

        await _context.SaveChangesAsync();
        await UpdateRoomAvailabilityAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Bookings/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var booking = await _context.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (booking == null) return NotFound();

        return View(booking);
    }

    // POST: Bookings/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null)
        {
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            await UpdateRoomAvailabilityAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Bookings/Receipt/5
    public async Task<IActionResult> Receipt(int? id)
    {
        if (id == null) return NotFound();

        var booking = await _context.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return NotFound();

        return View(booking);
    }

    // GET: Bookings/RoomHistory/5
    public async Task<IActionResult> RoomHistory(int roomId)
    {
        var room = await _context.Rooms.FindAsync(roomId);
        if (room == null) return NotFound();

        var history = await _context.Bookings
            .Include(b => b.Guest)
            .Where(b => b.RoomId == roomId)
            .OrderByDescending(b => b.CheckIn)
            .ToListAsync();

        ViewBag.Room = room;
        return View(history);
    }

    // GET: Bookings/RoomHistoryPdf/5
    public async Task<IActionResult> RoomHistoryPdf(int roomId)
    {
        var room = await _context.Rooms.FindAsync(roomId);
        if (room == null) return NotFound();

        var history = await _context.Bookings
            .Include(b => b.Guest)
            .Where(b => b.RoomId == roomId)
            .OrderByDescending(b => b.CheckIn)
            .ToListAsync();

        var view = new ViewAsPdf("RoomHistory", history)
        {
            FileName = $"Room-{room.Number}-History.pdf"
        };

        ViewBag.Room = room;
        return view;
    }

    private async Task<BookingViewModel> BuildViewModel(BookingViewModel? vm = null)
    {
        vm ??= new BookingViewModel();

        vm.Guests = await _context.Guests
            .OrderBy(g => g.Name)
            .Select(g => new SelectListItem { Value = g.Id.ToString(), Text = g.Name })
            .ToListAsync();

        vm.Rooms = await _context.Rooms
            .OrderBy(r => r.Number)
            .Select(r => new SelectListItem { Value = r.Id.ToString(), Text = $"{r.Number} ({r.Type})" })
            .ToListAsync();

        return vm;
    }

    private async Task<bool> ValidateBookingAsync(BookingViewModel vm, int? bookingId = null)
    {
        if (!ModelState.IsValid)
        {
            return false;
        }

        if (vm.CheckOut <= vm.CheckIn)
        {
            ModelState.AddModelError(nameof(vm.CheckOut), "Check-out must be after check-in.");
            return false;
        }

        var available = await IsRoomAvailable(vm.RoomId, vm.CheckIn, vm.CheckOut, bookingId);
        if (!available)
        {
            ModelState.AddModelError(nameof(vm.RoomId), "Room is already booked for the selected dates.");
            return false;
        }

        return true;
    }

    private async Task<bool> IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
    {
        return !await _context.Bookings.AnyAsync(b =>
            b.RoomId == roomId &&
            b.Status == "Confirmed" &&
            (!excludeBookingId.HasValue || b.Id != excludeBookingId.Value) &&
            ((checkIn >= b.CheckIn && checkIn < b.CheckOut) ||
             (checkOut > b.CheckIn && checkOut <= b.CheckOut) ||
             (checkIn <= b.CheckIn && checkOut >= b.CheckOut)));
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

