namespace JudgingEyes.Image4Net.Geometry
{
    /// <summary>
    /// Nonempty region with exclusive right and bottom edges.
    /// </summary>
    public readonly record struct PixelRegion
    {
        public int X { get; }

        public int Y { get; }

        public int Width { get; }

        public int Height { get; }

        //exclusive
        public int Right { get => X + Width; }

        //exclusive
        public int Bottom { get => Y + Height; }

        public PixelRegion(int x, int y, int width, int height)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(x);
            ArgumentOutOfRangeException.ThrowIfNegative(y);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
            
            if ((long)x + width > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(width), "The right edge exceeds the supported coordinate range.");
            
            if ((long)y + height > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(height), "The bottom edge exceeds the supported coordinate range.");
            
            X = x;
            Y = y;
            
            Width = width;
            Height = height;
        }

        public static PixelRegion FromSize(ImageSize size)
        {
            size.Validate();
            return new PixelRegion(0, 0, size.Width, size.Height);
        }

        /// <summary>
        /// Rejects default or out-of-bounds regions.
        /// </summary>
        public void ValidateWithin(ImageSize size)
        {
            size.Validate();
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Height);
            if ((long)X + Width > size.Width || (long)Y + Height > size.Height)
                throw new ArgumentOutOfRangeException(nameof(size), "The region must fit completely within the raster.");
        }
    }
}
