using System.Runtime.InteropServices;

namespace JudgingEyes.Image4Net.PixelFormats
{
    /// <summary>
    /// Packed RGBA, 8 bits per channel.
    /// </summary>
    /// <remarks>
    /// Alpha interpretation comes from the image descriptor.
    /// </remarks>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public record struct Rgba32 : IPixel<Rgba32>
    {
        //red
        public byte R;
        //green
        public byte G;
        //blue
        public byte B;
        //alpha
        public byte A;

        public static PixelFormat Format { get; } = new(nameof(Rgba32), 4, 4, 8, PixelChannelOrder.RGBA, PixelComponentType.UnsignedInteger);

        /// <summary>
        /// Opaque alpha by default.
        /// </summary>
        public Rgba32(byte r, byte g, byte b, byte a = byte.MaxValue)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }
    }
}
