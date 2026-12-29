using System.Numerics;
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

        public static Gray16 FromRgba32(Rgba32 pixel)
        {
            return new Gray16(PixelMath.ToLuma16(pixel));
        }

        public static Gray16 FromVector4(Vector4 pixel)
        {
            return new Gray16(PixelMath.ToLuma16(pixel));
        }

        public readonly Rgba32 ToRgba32()
        {
            byte value = PixelMath.ToByte(Value);
            return new Rgba32(value, value, value);
        }

        public readonly Vector4 ToVector4()
        {
            float value = Value / (float)ushort.MaxValue;
            return new Vector4(value, value, value, 1);
        }
    }
}
