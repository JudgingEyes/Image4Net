using System.Numerics;

namespace JudgingEyes.Image4Net.PixelFormats
{
    internal static class PixelMath
    {
        //BT.709 is the default because its primaries are shared with sRGB; BT.601 weights
        //remain useful for legacy SD/JPEG compatibility. This choice does not select a
        //future codec's YCbCr matrix or imply a color transform. Applying these weights
        //to samples without linearizing them produces weighted grayscale/luma, not
        //linear luminance. Both input paths share the same arithmetic and rounding.
        private const double _redWeight = 0.2126;
        private const double _greenWeight = 0.7152;
        private const double _blueWeight = 0.0722;

        internal static byte ToLuma8(Rgba32 pixel)
        {
            Vector4 normalized = pixel.ToVector4();
            return ToByte(WeightedSum(normalized.X, normalized.Y, normalized.Z));
        }

        internal static byte ToLuma8(Vector4 pixel)
        {
            return ToByte(ToLuma(pixel));
        }

        internal static ushort ToLuma16(Rgba32 pixel)
        {
            Vector4 normalized = pixel.ToVector4();
            return ToUInt16(WeightedSum(normalized.X, normalized.Y, normalized.Z));
        }

        internal static ushort ToLuma16(Vector4 pixel)
        {
            return ToUInt16(ToLuma(pixel));
        }

        internal static byte ToByte(ushort value)
        {
            return (byte)((value + 128) / 257);
        }

        //Double arithmetic keeps values just below a rounding midpoint below it.
        internal static Vector4 ScaleToByte(Vector4 pixel)
        {
            pixel = ClampComponents(pixel);
            return new Vector4(
                ToByte(pixel.X),
                ToByte(pixel.Y),
                ToByte(pixel.Z),
                ToByte(pixel.W));
        }

        private static double ToLuma(Vector4 pixel)
        {
            pixel = ClampComponents(pixel);
            return WeightedSum(pixel.X, pixel.Y, pixel.Z);
        }

        private static double WeightedSum(float red, float green, float blue)
        {
            return red * _redWeight + green * _greenWeight + blue * _blueWeight;
        }

        private static byte ToByte(double value)
        {
            return (byte)(value * byte.MaxValue + 0.5);
        }

        private static ushort ToUInt16(double value)
        {
            return (ushort)(value * ushort.MaxValue + 0.5);
        }

        private static Vector4 ClampComponents(Vector4 pixel)
        {
            pixel = Vector4.ConditionalSelect(Vector4.IsNaN(pixel), Vector4.Zero, pixel);
            return Vector4.Clamp(pixel, Vector4.Zero, Vector4.One);
        }
    }
}
