using PhotoBoothsWeb.Enums;

namespace PhotoBoothsWeb.Models
{
    public class BookingDto
    {
        public int BookingId { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public double TotalCost { get; set; }
        public BookingStatus Status { get; set; }
        public UserDto? User { get; set; }
        public PhotoBoothDto? Booth { get; set; }
    }
}
