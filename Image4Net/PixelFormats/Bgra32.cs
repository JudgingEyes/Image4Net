using System.Runtime.InteropServices;

namespace JudgingEyes.Image4Net.PixelFormats
{
    /// <summary>
    /// Packed BGRA, 8 bits per channel.
    /// </summary>
    /// <remarks>
    /// Alpha interpretation comes from the image descriptor.
    /// </remarks>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public record struct Bgra32 : IPixel<Bgra32>
    {
        //blue
        public byte B;
        //green
        public byte G;
        //red
        public byte R;
        //alpha
        public byte A;

        public static PixelFormat Format { get; } = new(nameof(Bgra32), 4, 4, 8, PixelChannelOrder.BGRA, PixelComponentType.UnsignedInteger);

        /// <summary>
        /// Opaque alpha by default.
        /// </summary>
        public Bgra32(byte b, byte g, byte r, byte a = byte.MaxValue)
        {
            B = b;
            G = g;
            R = r;
            A = a;
        }
    }
}
