using PhotoBoothsWeb.Enums;
using System.ComponentModel.DataAnnotations;

namespace PhotoBoothsWeb.Models
{
    public class CreatePhotoBoothRequest
    {
        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        [RegularExpression(@"^\w+$", ErrorMessage = "Name must consist of digits and/or letters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a booth type")]
        public PhotoBoothType Type { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [MinLength(50, ErrorMessage = "Description must be at least 50 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hourly rate is required")]
        [Range(0.01, 100000, ErrorMessage = "Hourly rate must be between $0.01 and $100,000")]
        public double HourlyRate { get; set; }

        [Required(ErrorMessage = "Please select availability status")]
        public PhotoBoothAvailability AvailabilityStatus { get; set; }

        [Required(ErrorMessage = "Please select a location")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a location")]
        public int LocationId { get; set; }
    }
}
