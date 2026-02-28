using System.ComponentModel.DataAnnotations;

namespace PhotoBoothsWeb.Enums
{
    public enum PhotoBoothAvailability
    {
        [Display(Name = "Available")]
        AVAILABLE = 0,

        [Display(Name = "Unavailable")]
        UNAVAILABLE = 1,

        [Display(Name = "Maintenance")]
        MAINTENANCE = 2
    }
}
