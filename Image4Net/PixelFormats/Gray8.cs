using System.Numerics;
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

        public static Gray8 FromRgba32(Rgba32 pixel)
        {
            return new Gray8(PixelMath.ToLuma8(pixel));
        }

        public static Gray8 FromVector4(Vector4 pixel)
        {
            return new Gray8(PixelMath.ToLuma8(pixel));
        }

        public readonly Rgba32 ToRgba32()
        {
            return new Rgba32(Value, Value, Value);
        }

        public readonly Vector4 ToVector4()
        {
            float value = Value / (float)byte.MaxValue;
            return new Vector4(value, value, value, 1);
        }
    }
}
