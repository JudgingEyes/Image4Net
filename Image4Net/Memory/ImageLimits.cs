using JudgingEyes.Image4Net.Geometry;

namespace JudgingEyes.Image4Net.Memory
{
    /// <summary>
    /// Per-image limits, checked before allocation.
    /// </summary>
    public sealed class ImageLimits
    {
        public int MaxWidth { get; }

        public int MaxHeight { get; }

        public long MaxPixels { get; }

        //includes stride padding
        public long MaxImageBytes { get; }

        public ImageLimits(int maxWidth = 32768, int maxHeight = 32768, 
         long maxPixels = 100000000, long maxImageBytes = 512L * 1024 * 1024)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxWidth);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxHeight);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPixels);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxImageBytes);

            MaxWidth = maxWidth;
            MaxHeight = maxHeight;
            MaxPixels = maxPixels;
            MaxImageBytes = maxImageBytes;
        }

        internal int ValidateAllocation(ImageSize size, int stridePixels, int bytesPerPixel)
        {
            size.Validate();
            if (stridePixels < size.Width)
                throw new ArgumentOutOfRangeException(nameof(stridePixels), "Stride must be at least the image width.");
            
            Check("width", MaxWidth, size.Width);
            Check("height", MaxHeight, size.Height);
            Check("pixels", MaxPixels, size.PixelCount);
            long length = checked((long)stridePixels * size.Height);
            Check("contiguous buffer pixels", Array.MaxLength, length);
            long byteCount = checked(length * bytesPerPixel);
            Check("image bytes", MaxImageBytes, byteCount);
            return checked((int)length);
        }

        private static void Check(string resource, long limit, long requested)
        {
            if (requested > limit)
                throw new ImageLimitExceededException(resource, limit, requested);
        }
    }
}
