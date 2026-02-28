using PhotoBooths.Enum;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PhotoBooths.DTO.Request
{
    public record UpdateBoothAvailabilityRequest
    {
        [Required]
        [Range(0, int.MaxValue)]
        public int BoothId { get; set; }

        [Required]
        [EnumDataType(typeof(PhotoBoothAvailability))]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PhotoBoothAvailability AvailabilityStatus { get; set; }
    }
}
