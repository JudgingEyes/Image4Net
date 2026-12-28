using JudgingEyes.Image4Net.PixelFormats;

namespace JudgingEyes.Image4Net.Codecs
{
    /// <summary>
    /// Encoder for one file format.
    /// </summary>
    /// <remarks>
    /// Registered encoder instances must support concurrent calls with distinct sources and streams.
    /// </remarks>
    public interface IImageEncoder
    {
        ImageFormat Format { get; }

        /// <summary>
        /// Encodes pixels; source and stream remain open.
        /// </summary>
        /// <typeparam name="TPixel">The source pixel storage format.</typeparam>
        /// <param name="source">A caller-owned source whose advertised access capabilities must be respected.</param>
        /// <param name="output">A caller-owned writable stream; data is written at its current position.</param>
        /// <param name="options">Configuration and resource limits to apply to temporary allocations.</param>
        /// <param name="cancellationToken">Cooperative cancellation.</param>
        /// <remarks>
        /// Unsupported pixel formats or access patterns must fail explicitly. Cancellation or
        /// failure may leave partial encoded output; implementations do not roll back the stream.
        /// </remarks>
        ValueTask EncodeAsync<TPixel>(IPixelSource<TPixel> source, Stream output, EncoderOptions options, CancellationToken cancellationToken = default)
            where TPixel : unmanaged, IPixel<TPixel>;
    }
}
