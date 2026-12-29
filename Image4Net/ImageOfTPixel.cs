using System.Runtime.CompilerServices;
using JudgingEyes.Image4Net.Color;
using JudgingEyes.Image4Net.Geometry;
using JudgingEyes.Image4Net.Memory;
using JudgingEyes.Image4Net.PixelFormats;

namespace JudgingEyes.Image4Net
{
    /// <summary>
    /// Mutable raster with contiguous typed pixels and optional row padding.
    /// </summary>
    /// <remarks>
    /// The image owns its buffer. Keep it strongly reachable and undisposed until the last use
    /// of every borrowed span. Use a using scope, or GC.KeepAlive(image) after the last borrowed
    /// use when needed. Spans do not retain the image or its budget reservation.
    /// Concurrent pixel access, processing and disposal require caller synchronization.
    /// This initial implementation is single-frame and limited to one contiguous buffer.
    /// </remarks>
    public sealed class Image<TPixel> : Image, IPixelSource<TPixel>, IPixelSink<TPixel> where TPixel : unmanaged, IPixel<TPixel>
    {
        private readonly PixelBuffer<TPixel> _buffer;

        //pixels, including padding
        public int StridePixels { get; }

        public PixelAccessCapabilities Capabilities { get => PixelAccessCapabilities.SequentialRows | PixelAccessCapabilities.RandomRows | PixelAccessCapabilities.Regions; }

        public TPixel this[int x, int y]
        {
            get
            {
                ThrowIfDisposed();
                ValidateX(x);
                return GetPixelRowSpan(y)[x];
            }

            set
            {
                ThrowIfDisposed();
                ValidateX(x);
                GetPixelRowSpan(y)[x] = value;
            }
        }

        /// <summary>
        /// Zero-initialized pixels, including alpha.
        /// </summary>
        public Image(int width, int height, ImageConfiguration? configuration = null, int? stridePixels = null) : this(CreateDescriptor(width, height), configuration, stridePixels)
        {
        }

        /// <summary>
        /// Zero-initialized pixels with explicit interpretation and stride.
        /// </summary>
        public Image(ImageDescriptor descriptor, ImageConfiguration? configuration = null, int? stridePixels = null) : base(descriptor, configuration ?? ImageConfiguration.Default)
        {
            if (descriptor.PixelFormat != TPixel.Format || Unsafe.SizeOf<TPixel>() != descriptor.PixelFormat.BytesPerPixel)
                throw new ArgumentException("The descriptor must match the pixel type and its storage size.", nameof(descriptor));
            StridePixels = stridePixels ?? Width;
            int length = Configuration.Limits.ValidateAllocation(descriptor.Size, StridePixels, Unsafe.SizeOf<TPixel>());
            _buffer = PixelBuffer<TPixel>.Allocate(length, Configuration);
        }

        /// <summary>
        /// Borrows an active row, excluding padding.
        /// </summary>
        /// <remarks>
        /// Keep the image strongly reachable and undisposed until the span's last use.
        /// A using scope or GC.KeepAlive(image) after that use preserves the required lifetime.
        /// </remarks>
        public Span<TPixel> GetPixelRowSpan(int y)
        {
            ThrowIfDisposed();
            if ((uint)y >= (uint)Height)
                throw new ArgumentOutOfRangeException(nameof(y));
            return _buffer.Memory.Span.Slice(y * StridePixels, Width);
        }

        /// <summary>
        /// Fills active pixels; padding is unchanged.
        /// </summary>
        public void Fill(TPixel pixel)
        {
            ThrowIfDisposed();
            for (int y = 0; y < Height; y++) GetPixelRowSpan(y).Fill(pixel);
        }

        /// <summary>
        /// Independent pixels; descriptor and configuration are shared.
        /// </summary>
        public Image<TPixel> Clone()
        {
            ThrowIfDisposed();
            Image<TPixel> copy = new(Descriptor, Configuration, StridePixels);
            try
            {
                for (int y = 0; y < Height; y++) GetPixelRowSpan(y).CopyTo(copy.GetPixelRowSpan(y));
                return copy;
            }
            catch
            {
                copy.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Copies a region into caller-owned memory; stride is in pixels.
        /// </summary>
        /// <param name="region">Region to read.</param>
        /// <param name="destination">Caller-owned buffer.</param>
        /// <param name="destinationStridePixels">Row stride in pixels.</param>
        /// <param name="cancellationToken">Cooperative cancellation.</param>
        /// <returns>Completed after the synchronous copy.</returns>
        public ValueTask ReadRegionAsync(PixelRegion region, Memory<TPixel> destination, int destinationStridePixels, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            ValidateTransfer(region, destination.Length, destinationStridePixels);
            cancellationToken.ThrowIfCancellationRequested();
            for (int row = 0; row < region.Height; row++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                GetPixelRowSpan(region.Y + row).Slice(region.X, region.Width).CopyTo(destination.Span.Slice(row * destinationStridePixels, region.Width));
            }

            return ValueTask.CompletedTask;
        }

        /// <summary>
        /// Copies pixels into a region; stride is in pixels.
        /// </summary>
        /// <param name="region">Region to write.</param>
        /// <param name="source">Caller-owned buffer.</param>
        /// <param name="sourceStridePixels">Row stride in pixels.</param>
        /// <param name="cancellationToken">Cooperative cancellation.</param>
        /// <returns>Completed after the synchronous copy.</returns>
        public ValueTask WriteRegionAsync(PixelRegion region, ReadOnlyMemory<TPixel> source, int sourceStridePixels, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            ValidateTransfer(region, source.Length, sourceStridePixels);
            cancellationToken.ThrowIfCancellationRequested();
            for (int row = 0; row < region.Height; row++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                source.Span.Slice(row * sourceStridePixels, region.Width).CopyTo(GetPixelRowSpan(region.Y + row).Slice(region.X, region.Width));
            }

            return ValueTask.CompletedTask;
        }

        protected override void DisposeCore()
        {
            _buffer.Dispose();
        }

        private void ValidateTransfer(PixelRegion region, int bufferLength, int stridePixels)
        {
            region.ValidateWithin(Descriptor.Size);
            if (stridePixels < region.Width)
                throw new ArgumentOutOfRangeException(nameof(stridePixels), "Stride must be at least the region width.");
            long required = checked((long)(region.Height - 1) * stridePixels + region.Width);
            if (required > bufferLength)
                throw new ArgumentException("The transfer buffer is too small for the region and stride.", nameof(bufferLength));
        }

        private void ValidateX(int x)
        {
            if ((uint)x >= (uint)Width)
                throw new ArgumentOutOfRangeException(nameof(x));
        }

        private static ImageDescriptor CreateDescriptor(int width, int height)
        {
            PixelFormat format = TPixel.Format;
            AlphaMode alphaMode = format.ChannelOrder is PixelChannelOrder.RGBA or PixelChannelOrder.BGRA ? AlphaMode.Straight : AlphaMode.None;
            return new ImageDescriptor(new ImageSize(width, height), format, alphaMode);
        }
    }
}
