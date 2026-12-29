using System.Runtime.InteropServices;

namespace JudgingEyes.Image4Net.PixelFormats
{
    /// <summary>
    /// Converts rows of pixels between storage formats.
    /// </summary>
    public static class PixelConverter
    {
        /// <summary>
        /// Converts every source pixel; extra destination pixels are left unchanged.
        /// </summary>
        /// <remarks>
        /// The buffers must not overlap. Alpha and color follow the rules described in IPixel.
        /// </remarks>
        /// <exception cref="ArgumentException">The destination is shorter than the source.</exception>
        public static void Convert<TSource, TDestination>(ReadOnlySpan<TSource> source, Span<TDestination> destination)
            where TSource : unmanaged, IPixel<TSource>
            where TDestination : unmanaged, IPixel<TDestination>
        {
            if (destination.Length < source.Length)
                throw new ArgumentException("The destination is shorter than the source.", nameof(destination));

            if (typeof(TSource) == typeof(TDestination))
            {
                MemoryMarshal.Cast<TSource, TDestination>(source).CopyTo(destination);
                return;
            }

            destination = destination[..source.Length];

            //8-bit sources fit Rgba32 exactly. Gray16 can also narrow directly to the
            //built-in 8-bit layouts; other conversions retain the Vector4 precision.
            bool useRgba32 = TSource.Format is { ComponentType: PixelComponentType.UnsignedInteger, BitsPerChannel: 8 }
                || (typeof(TSource) == typeof(Gray16)
                    && (typeof(TDestination) == typeof(Gray8)
                        || typeof(TDestination) == typeof(Rgb24)
                        || typeof(TDestination) == typeof(Rgba32)
                        || typeof(TDestination) == typeof(Bgra32)));

            if (useRgba32)
            {
                for (int i = 0; i < source.Length; i++)
                    destination[i] = TDestination.FromRgba32(source[i].ToRgba32());

                return;
            }

            for (int i = 0; i < source.Length; i++)
                destination[i] = TDestination.FromVector4(source[i].ToVector4());
        }
    }
}
