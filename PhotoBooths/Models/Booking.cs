using PhotoBooths.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoBooths.Models
{
    [Table("bookings")]
    public class Booking
    {
        [Column("booking_id")]
        public int BookingId { get; set; }

        [Column("start_date_time")]
        public DateTime StartDateTime { get; set; }
        [Column("end_date_time")]
        public DateTime EndDateTime { get; set; }
        [Column("total_cost")]
        public double TotalCost { get; set; }
        [Column("status")]
        public BookingStatus Status { get; set; }

        public required User User { get; set; }
        public required PhotoBooth Booth { get; set; }
    }
}
