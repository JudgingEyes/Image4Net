using System.Runtime.InteropServices;

namespace JudgingEyes.Image4Net.PixelFormats
{
    /// <summary>
    /// Packed 16-bit grayscale, native byte order.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public record struct Gray16 : IPixel<Gray16>
    {
        //grayscale
        public ushort Value;

        public static PixelFormat Format { get; } = new(nameof(Gray16), 2, 1, 16, PixelChannelOrder.Gray, PixelComponentType.UnsignedInteger);

        public Gray16(ushort value)
        {
            Value = value;
        }
    }
}
