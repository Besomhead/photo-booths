using System.ComponentModel;

namespace PhotoBooths.Enum
{
    public enum PhotoBoothType
    {
        [Description("Open Air")]
        OPEN_AIR,
        [Description("Enclosed")]
        ENCLOSED,
        [Description("Mirror Booth")]
        MIRROR_BOOTH,
    }
}