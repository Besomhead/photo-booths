using PhotoBooths.Enum;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PhotoBooths.DTO.Request
{
    public record CreatePhotoBoothRequest
    {
        [Required]
        [MinLength(3)]
        [RegularExpression(@"^\w+$", ErrorMessage = "Name must consist of digits and/or letters")]
        public required string Name { get; set; }

        [Required]
        [EnumDataType(typeof(PhotoBoothType))]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PhotoBoothType Type { get; set; }

        [Required]
        [MinLength(50)]
        [RegularExpression(@"^[A-z\s]+[A-z\s\.\,]*$", ErrorMessage = "Description must consist of letters, spaces and/or punctuation marks")]
        public required string Description { get; set; }

        [Required]
        [Range(0.1, 100000)]
        public double HourlyRate { get; set; }

        [Required]
        [EnumDataType(typeof(PhotoBoothAvailability))]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PhotoBoothAvailability AvailabilityStatus { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int LocationId { get; set; }
    }
}
