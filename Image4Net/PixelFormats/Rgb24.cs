using System.Numerics;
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

        public static Rgb24 FromRgba32(Rgba32 pixel)
        {
            return new Rgb24(pixel.R, pixel.G, pixel.B);
        }

        public static Rgb24 FromVector4(Vector4 pixel)
        {
            Vector4 scaled = PixelMath.ScaleToByte(pixel);
            return new Rgb24((byte)scaled.X, (byte)scaled.Y, (byte)scaled.Z);
        }

        public readonly Rgba32 ToRgba32()
        {
            return new Rgba32(R, G, B);
        }

        public readonly Vector4 ToVector4()
        {
            return new Vector4(R, G, B, byte.MaxValue) / byte.MaxValue;
        }
    }
}
