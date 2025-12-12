using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingManagement.Models;

public class Booking
{
    public int Id { get; set; }

    [Required]
    public int GuestId { get; set; }

    [Required]
    public int RoomId { get; set; }

    [DataType(DataType.Date)]
    public DateTime CheckIn { get; set; }

    [DataType(DataType.Date)]
    public DateTime CheckOut { get; set; }

    [Required, StringLength(20)]
    public string Status { get; set; } = "Confirmed";

    public Guest? Guest { get; set; }
    public Room? Room { get; set; }
}

