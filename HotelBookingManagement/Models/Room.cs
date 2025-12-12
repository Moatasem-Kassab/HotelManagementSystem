using System.ComponentModel.DataAnnotations;

namespace HotelBookingManagement.Models;

public class Room
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    public string Number { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Type { get; set; } = string.Empty;

    [Range(0, 100000)]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Required, StringLength(20)]
    public string Availability { get; set; } = "Available";

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

