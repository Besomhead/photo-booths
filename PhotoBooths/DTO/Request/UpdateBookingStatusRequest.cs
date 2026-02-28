using PhotoBooths.Enum;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PhotoBooths.DTO.Request
{
    public record UpdateBookingStatusRequest
    {
        [Required]
        [Range(0, int.MaxValue)]
        public int BookingId { get; set; }

        [Required]
        [EnumDataType(typeof(BookingStatus))]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public BookingStatus BookingStatus { get; set; }
    }
}
