using System.Runtime.InteropServices;

namespace JudgingEyes.Image4Net.PixelFormats
{
    /// <summary>
    /// Packed 8-bit grayscale.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public record struct Gray8 : IPixel<Gray8>
    {
        //grayscale
        public byte Value;

        public static PixelFormat Format { get; } = new(nameof(Gray8), 1, 1, 8, PixelChannelOrder.Gray, PixelComponentType.UnsignedInteger);

        public Gray8(byte value)
        {
            Value = value;
        }
    }
}
