namespace JudgingEyes.Image4Net.Geometry
{
    /// <summary>
    /// Positive raster dimensions in pixels.
    /// </summary>
    public readonly record struct ImageSize
    {
        public int Width { get; }

        public int Height { get; }

        public long PixelCount { get => (long)Width * Height; }

        public ImageSize(int width, int height)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

            Width = width;
            Height = height;
        }

        /// <summary>
        /// Rejects invalid and default dimensions.
        /// </summary>
        public void Validate()
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Height);
        }
    }
}
