using PhotoBooths.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PhotoBooths.Models
{

    [Table("photo_booths")]
    public class PhotoBooth
    {
        [Key]
        [Column("booth_id")]
        public int BoothId { get; set; }
        [Column("name")]
        public required string Name { get; set; }
        [Column("type")]
        public PhotoBoothType Type { get; set; }
        [Column("description")]
        public required string Description { get; set; }
        [Column("hourly_rate")]
        public double HourlyRate { get; set; }
        [Column("availability_status")]
        public PhotoBoothAvailability AvailabilityStatus { get; set; }

        public required Location Location { get; set; }

        public List<BoothReview> Reviews { get; set; } = [];
        [JsonIgnore]
        public List<Booking> Bookings { get; set; } = [];
    }
}
