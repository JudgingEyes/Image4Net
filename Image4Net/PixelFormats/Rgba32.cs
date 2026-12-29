using System.Numerics;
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

        public static Rgba32 FromRgba32(Rgba32 pixel)
        {
            return pixel;
        }

        public static Rgba32 FromVector4(Vector4 pixel)
        {
            Vector4 scaled = PixelMath.ScaleToByte(pixel);
            return new Rgba32((byte)scaled.X, (byte)scaled.Y, (byte)scaled.Z, (byte)scaled.W);
        }

        public readonly Rgba32 ToRgba32()
        {
            return this;
        }

        public readonly Vector4 ToVector4()
        {
            return new Vector4(R, G, B, A) / byte.MaxValue;
        }
    }
}
