using JudgingEyes.Image4Net.PixelFormats;

namespace JudgingEyes.Image4Net.Processing
{
    /// <summary>
    /// In-place raster processor.
    /// </summary>
    /// <remarks>
    /// The caller owns the image. Implementations must preserve its descriptor and dimensions,
    /// honor cancellation and use its configuration for temporary pixel allocations.
    /// Failure or cancellation may leave partially modified pixels; no rollback is implied.
    /// </remarks>
    public interface IImageProcessor<TPixel> where TPixel : unmanaged, IPixel<TPixel>
    {
        /// <summary>
        /// Applies an operation without taking ownership of the supplied image.
        /// </summary>
        ValueTask ProcessAsync(Image<TPixel> image, CancellationToken cancellationToken = default);
    }
}
