using PhotoBoothsWeb.Enums;
using System.ComponentModel.DataAnnotations;

namespace PhotoBoothsWeb.Models
{
    public class UpdateBoothAvailabilityRequest
    {
        [Required]
        public int BoothId { get; set; }

        [Required]
        public PhotoBoothAvailability AvailabilityStatus { get; set; }
    }
}