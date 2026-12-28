using JudgingEyes.Image4Net.Geometry;
using JudgingEyes.Image4Net.PixelFormats;

namespace JudgingEyes.Image4Net
{
    /// <summary>
    /// Readable pixels with explicit access capabilities and lifetime.
    /// </summary>
    /// <remarks>
    /// Consumers borrow the source; only its owner disposes it. Concurrent access depends on the implementation.
    /// </remarks>
    public interface IPixelSource<TPixel> : IDisposable where TPixel : unmanaged, IPixel<TPixel>
    {
        ImageDescriptor Descriptor { get; }

        PixelAccessCapabilities Capabilities { get; }

        /// <summary>
        /// Copies a region into caller-owned memory; stride is in pixels.
        /// </summary>
        /// <remarks>
        /// The destination must fit (height - 1) * stride + width pixels. Only active row pixels
        /// are written. A failure or cancellation may leave a partially written destination.
        /// </remarks>
        ValueTask ReadRegionAsync(PixelRegion region, Memory<TPixel> destination, int destinationStridePixels, CancellationToken cancellationToken = default);
    }
}
