using System.ComponentModel;

namespace PhotoBooths.Enum
{
    public enum PhotoBoothAvailability
    {
        [Description("Available")]
        AVAILABLE,
        [Description("Unavailable")]
        UNAVAILABLE,
        [Description("Maintenance")]
        MAINTENANCE,
    }
}