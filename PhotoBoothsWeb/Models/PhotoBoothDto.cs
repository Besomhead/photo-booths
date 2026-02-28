using PhotoBoothsWeb.Enums;

namespace PhotoBoothsWeb.Models
{
    public class PhotoBoothDto
    {
        public int BoothId { get; set; }
        public string Name { get; set; } = string.Empty;
        public PhotoBoothType Type { get; set; }
        public string Description { get; set; } = string.Empty;
        public double HourlyRate { get; set; }
        public PhotoBoothAvailability AvailabilityStatus { get; set; }
    }
}