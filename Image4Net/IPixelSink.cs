using JudgingEyes.Image4Net.Geometry;
using JudgingEyes.Image4Net.PixelFormats;

namespace JudgingEyes.Image4Net
{
    /// <summary>
    /// Writable pixels with explicit lifetime.
    /// </summary>
    /// <remarks>
    /// Consumers borrow the sink; only its owner disposes it. Concurrent access depends on the implementation.
    /// </remarks>
    public interface IPixelSink<TPixel> : IDisposable where TPixel : unmanaged, IPixel<TPixel>
    {
        ImageDescriptor Descriptor { get; }

        PixelAccessCapabilities Capabilities { get; }

        /// <summary>
        /// Copies pixels into a region; stride is in pixels.
        /// </summary>
        /// <remarks>
        /// The source must fit (height - 1) * stride + width pixels. Padding is ignored.
        /// A failure or cancellation may leave partially modified pixels.
        /// </remarks>
        ValueTask WriteRegionAsync(PixelRegion region, ReadOnlyMemory<TPixel> source, int sourceStridePixels, CancellationToken cancellationToken = default);
    }
}
