using PhotoBoothsWeb.Enums;
using System.ComponentModel.DataAnnotations;

namespace PhotoBoothsWeb.Models
{
    public class UpdateBookingStatusRequest
    {
        [Required]
        public int BookingId { get; set; }

        [Required]
        public BookingStatus BookingStatus { get; set; }
    }
}
