using System.ComponentModel.DataAnnotations;

namespace PhotoBooths.DTO.Request
{
    public record CreateBookingRequest : IValidatableObject
    {
        private readonly TimeSpan _openTime = new(8, 0, 0);
        private readonly TimeSpan _closeTime = new(22, 0, 0);

        [Required]
        [Range(0, int.MaxValue)]
        public int UserId { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int BoothId { get; set; }

        [Required]
        [Range(0.1, double.MaxValue)]
        public double TotalCost { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Range(typeof(DateTime), "2025-01-01T08:00:00", "2030-01-01T22:00:00")]
        public DateTime StartDateTime { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Range(typeof(DateTime), "2025-01-01T08:00:00", "2030-01-01T22:00:00")]
        public DateTime EndDateTime { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDateTime > EndDateTime)
            {
                yield return new ValidationResult
                    (
                        "StartDateTime must be before EndDateTime",
                        [nameof(StartDateTime)]
                    );
            }
            else if (StartDateTime.TimeOfDay < _openTime || StartDateTime.TimeOfDay > _closeTime)
            {
                yield return new ValidationResult
                    (
                        $"StartDateTime must be between {_openTime} and {_closeTime}",
                        [nameof(StartDateTime)]
                    );
            }
            else if (EndDateTime.TimeOfDay < _openTime || EndDateTime.TimeOfDay > _closeTime)
            {
                yield return new ValidationResult
                    (
                        $"EndDateTime must be between {_openTime} and {_closeTime}",
                        [nameof(EndDateTime)]
                    );
            }
        }
    }
}