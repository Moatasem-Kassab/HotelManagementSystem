using System.ComponentModel.DataAnnotations;
using HotelBookingManagement.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelBookingManagement.ViewModels;

public class BookingViewModel
{
    public int? Id { get; set; }

    [Required]
    public int GuestId { get; set; }

    [Required]
    public int RoomId { get; set; }

    [DataType(DataType.Date)]
    public DateTime CheckIn { get; set; }

    [DataType(DataType.Date)]
    public DateTime CheckOut { get; set; }

    public string Status { get; set; } = "Confirmed";

    public IEnumerable<SelectListItem> Guests { get; set; } = Enumerable.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Rooms { get; set; } = Enumerable.Empty<SelectListItem>();
}

