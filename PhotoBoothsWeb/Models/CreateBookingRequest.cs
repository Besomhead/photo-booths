using System.ComponentModel.DataAnnotations;

namespace PhotoBoothsWeb.Models
{
    public class CreateBookingRequest : IValidatableObject
    {
        private const string TotalCostErrorMessage = "Please select valid dates to calculate the cost";

        [Required]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Please select a photo booth")]
        public int BoothId { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = TotalCostErrorMessage)]
        public double? TotalCost { get; set; }

        [Required(ErrorMessage = "Start date and time is required")]
        public DateTime StartDateTime { get; set; }

        [Required(ErrorMessage = "End date and time is required")]
        public DateTime EndDateTime { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDateTime <= StartDateTime)
            {
                yield return new ValidationResult(
                    "End date must be after start date",
                    new[] { nameof(EndDateTime) }
                );
            }

            if (StartDateTime.TimeOfDay < TimeSpan.FromHours(8) || StartDateTime.TimeOfDay > TimeSpan.FromHours(22))
            {
                yield return new ValidationResult(
                    "Start time must be between 08:00 and 22:00",
                    new[] { nameof(StartDateTime) }
                );
            }

            if (EndDateTime.TimeOfDay < TimeSpan.FromHours(8) || EndDateTime.TimeOfDay > TimeSpan.FromHours(22))
            {
                yield return new ValidationResult(
                    "End time must be between 08:00 and 22:00",
                    new[] { nameof(EndDateTime) }
                );
            }

            if (!TotalCost.HasValue || TotalCost.Value <= 0)
            {
                yield return new ValidationResult(
                    TotalCostErrorMessage,
                    new[] { nameof(TotalCost) }
                );
            }
        }
    }
}
