using System.ComponentModel;

namespace PhotoBooths.Enum
{
    public enum BookingStatus
    {
        [Description("Pending")]
        PENDING,
        [Description("Confirmed")]
        CONFIRMED,
        [Description("Cancelled")]
        CANCELLED,
    }
}