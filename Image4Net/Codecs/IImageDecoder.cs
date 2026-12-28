using JudgingEyes.Image4Net.PixelFormats;

namespace JudgingEyes.Image4Net.Codecs
{
    /// <summary>
    /// Identification and decoding for one file format.
    /// </summary>
    /// <remarks>
    /// The caller owns the input stream. Implementations must leave it open and document
    /// seeking requirements. Methods consume input from its current position; they need
    /// not restore the position. Unsupported operations must throw NotSupportedException.
    /// Registered decoder instances must support concurrent calls with distinct streams.
    /// </remarks>
    public interface IImageDecoder
    {
        ImageFormat Format { get; }

        ImageCodecCapabilities Capabilities { get; }

        /// <summary>
        /// Reads metadata without allocating a raster.
        /// </summary>
        /// <param name="input">A caller-owned readable stream positioned at the encoded image.</param>
        /// <param name="options">Configuration and resource limits to apply.</param>
        /// <param name="cancellationToken">Cooperative cancellation.</param>
        ValueTask<ImageDescriptor> IdentifyAsync(Stream input, DecoderOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Decodes into a caller-owned raster.
        /// </summary>
        /// <typeparam name="TPixel">The requested storage format; unsupported conversion must be reported explicitly.</typeparam>
        /// <param name="input">A caller-owned readable stream positioned at the encoded image.</param>
        /// <param name="options">Configuration whose limits must be validated before allocating image storage.</param>
        /// <param name="cancellationToken">Cooperative cancellation.</param>
        /// <remarks>
        /// The caller must dispose the returned image. On failure or cancellation, the decoder
        /// must dispose any images and other resources it has allocated. Implementations must
        /// honor configured dimensions and memory limits and must not expose uninitialized pixels.
        /// </remarks>
        ValueTask<Image<TPixel>> DecodeAsync<TPixel>(Stream input, DecoderOptions options, CancellationToken cancellationToken = default)
            where TPixel : unmanaged, IPixel<TPixel>;
    }
}
