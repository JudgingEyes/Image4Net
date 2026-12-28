namespace JudgingEyes.Image4Net.Codecs
{
    /// <summary>
    /// Detects a file format from its header.
    /// </summary>
    /// <remarks>
    /// Implementations must support concurrent calls and must not retain the supplied span.
    /// </remarks>
    public interface IImageFormatDetector
    {
        //minimum header bytes
        int HeaderSize { get; }

        /// <summary>
        /// Returns the detected format, or null.
        /// </summary>
        /// <param name="header">An input prefix containing at least HeaderSize bytes.</param>
        ImageFormat? Detect(ReadOnlySpan<byte> header);
    }
}
