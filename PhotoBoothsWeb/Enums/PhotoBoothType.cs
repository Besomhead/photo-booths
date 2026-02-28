using System.ComponentModel.DataAnnotations;

namespace PhotoBoothsWeb.Enums
{
    public enum PhotoBoothType
    {
        [Display(Name = "Open Air")]
        OPEN_AIR = 0,

        [Display(Name = "Enclosed")]
        ENCLOSED = 1,

        [Display(Name = "Mirror Booth")]
        MIRROR_BOOTH = 2
    }
}
