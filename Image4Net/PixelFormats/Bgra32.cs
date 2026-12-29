using System.Numerics;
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

        public static Bgra32 FromRgba32(Rgba32 pixel)
        {
            return new Bgra32(pixel.B, pixel.G, pixel.R, pixel.A);
        }

        public static Bgra32 FromVector4(Vector4 pixel)
        {
            Vector4 scaled = PixelMath.ScaleToByte(pixel);
            return new Bgra32((byte)scaled.Z, (byte)scaled.Y, (byte)scaled.X, (byte)scaled.W);
        }

        public readonly Rgba32 ToRgba32()
        {
            return new Rgba32(R, G, B, A);
        }

        public readonly Vector4 ToVector4()
        {
            return new Vector4(R, G, B, A) / byte.MaxValue;
        }
    }
}
