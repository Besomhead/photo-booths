using PhotoBooths.Enum;
using System.Text.Json.Serialization;

namespace PhotoBooths.DTO
{
    public class PhotoBoothDto
    {
        public int BoothId { get; set; }
        public string Name { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PhotoBoothType Type { get; set; }
        public string Description { get; set; }
        public double HourlyRate { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PhotoBoothAvailability AvailabilityStatus { get; set; }

        public PhotoBoothDto(int boothId,
                             string name,
                             PhotoBoothType type,
                             string description,
                             double hourlyRate,
                             PhotoBoothAvailability availabilityStatus)
        {
            BoothId = boothId;
            Name = name;
            Type = type;
            Description = description;
            HourlyRate = hourlyRate;
            AvailabilityStatus = availabilityStatus;
        }
    }
}
