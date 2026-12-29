using System.Numerics;

namespace JudgingEyes.Image4Net.PixelFormats
{
    /// <summary>
    /// Unmanaged pixel layout and its conversions.
    /// </summary>
    /// <remarks>
    /// Conversions only change storage: color space, transfer function and alpha interpretation
    /// are not considered. Layouts without alpha read as opaque, and drop alpha when written.
    /// </remarks>
    /// <typeparam name="TSelf">The implementing pixel type.</typeparam>
    public interface IPixel<TSelf> where TSelf : unmanaged, IPixel<TSelf>
    {
        static abstract PixelFormat Format { get; }

        static abstract TSelf FromRgba32(Rgba32 pixel);

        /// <summary>
        /// Converts RGBA components from the 0..1 range. Integer layouts clamp each component,
        /// map NaN to zero and round to the nearest value, with midpoint ties rounded upward.
        /// </summary>
        static abstract TSelf FromVector4(Vector4 pixel);

        Rgba32 ToRgba32();

        /// <summary>
        /// Returns RGBA components in the 0..1 range.
        /// </summary>
        Vector4 ToVector4();
    }
}
