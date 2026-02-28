using PhotoBooths.Enum;
using System.Text.Json.Serialization;

namespace PhotoBooths.DTO
{
    public record BookingDto
    {
        public int BookingId { get; set; }

        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public double TotalCost { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public BookingStatus Status { get; set; }

        public UserDto User { get; set; }
        public PhotoBoothDto Booth { get; set; }


        public BookingDto(
            int bookingId,
            DateTime startDateTime,
            DateTime endDateTime,
            double totalCost,
            BookingStatus status,
            UserDto user,
            PhotoBoothDto booth)
        {
            BookingId = bookingId;
            StartDateTime = startDateTime;
            EndDateTime = endDateTime;
            TotalCost = totalCost;
            Status = status;
            User = user;
            Booth = booth;
        }
    }
}
