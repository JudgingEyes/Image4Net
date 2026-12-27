using System.Runtime.InteropServices;

namespace JudgingEyes.Image4Net.PixelFormats
{
    /// <summary>
    /// Packed RGB, 8 bits per channel.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public record struct Rgb24 : IPixel<Rgb24>
    {
        //red
        public byte R;
        //green
        public byte G;
        //blue
        public byte B;

        public static PixelFormat Format { get; } = new(nameof(Rgb24), 3, 3, 8, PixelChannelOrder.RGB, PixelComponentType.UnsignedInteger);

        public Rgb24(byte r, byte g, byte b)
        {
            R = r;
            G = g;
            B = b;
        }
    }
}
