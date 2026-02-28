using System.ComponentModel.DataAnnotations;

namespace PhotoBoothsWeb.Enums
{
    public enum BookingStatus
    {
        [Display(Name = "Pending")]
        PENDING = 0,

        [Display(Name = "Confirmed")]
        CONFIRMED = 1,

        [Display(Name = "Cancelled")]
        CANCELLED = 2
    }
}
