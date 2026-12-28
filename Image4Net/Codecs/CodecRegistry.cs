using System.Diagnostics.CodeAnalysis;

namespace JudgingEyes.Image4Net.Codecs
{
    /// <summary>
    /// Explicit detector, decoder and encoder registration.
    /// </summary>
    /// <remarks>
    /// Registration and lookup are thread safe. Detection takes a snapshot of the current detector
    /// list and calls providers outside the registry lock. Providers remain owned by the caller.
    /// A registry starts empty and does not imply support for any concrete encoded format.
    /// </remarks>
    public sealed class CodecRegistry
    {
        private readonly object _lockSync = new();
        private readonly List<(IImageFormatDetector Detector, int HeaderSize)> _detectors = [];
        private readonly Dictionary<string, IImageDecoder> _decoders = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, IImageEncoder> _encoders = new(StringComparer.OrdinalIgnoreCase);

        //zero when empty
        public int MaximumHeaderSize
        {
            get
            {
                lock (_lockSync)
                {
                    return _detectors.Count == 0 ? 0 : _detectors.Max(entry => entry.HeaderSize);
                }
            }
        }

        /// <summary>
        /// Appends a detector in detection order.
        /// </summary>
        /// <param name="detector">Positive, stable header size.</param>
        /// <exception cref="ArgumentException">Already registered.</exception>
        public void RegisterDetector(IImageFormatDetector detector)
        {
            ArgumentNullException.ThrowIfNull(detector);
            
            int headerSize = detector.HeaderSize;
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(headerSize, nameof(detector));
            
            lock (_lockSync)
            {
                if (_detectors.Any(entry => ReferenceEquals(entry.Detector, detector)))
                    throw new ArgumentException("This detector is already registered.", nameof(detector));
                _detectors.Add((detector, headerSize));
            }
        }

        /// <summary>
        /// Rejects duplicate format names, case-insensitive.
        /// </summary>
        public void RegisterDecoder(IImageDecoder decoder)
        {
            ArgumentNullException.ThrowIfNull(decoder);
            ImageFormat format = decoder.Format;
            ArgumentNullException.ThrowIfNull(format);
            
            lock (_lockSync)
            {
                if (!_decoders.TryAdd(format.Name, decoder))
                    throw new ArgumentException($"A decoder for '{format.Name}' is already registered.", nameof(decoder));
            }
        }

        /// <summary>
        /// Rejects duplicate format names, case-insensitive.
        /// </summary>
        public void RegisterEncoder(IImageEncoder encoder)
        {
            ArgumentNullException.ThrowIfNull(encoder);
            ImageFormat format = encoder.Format;
            ArgumentNullException.ThrowIfNull(format);
            
            lock (_lockSync)
            {
                if (!_encoders.TryAdd(format.Name, encoder))
                    throw new ArgumentException($"An encoder for '{format.Name}' is already registered.", nameof(encoder));
            }
        }

        /// <summary>
        /// First matching format in registration order.
        /// </summary>
        /// <param name="header">Detectors needing more bytes are skipped.</param>
        /// <returns>
        /// Matching format, or null.
        /// </returns>
        /// <remarks>
        /// The input is not consumed. Exceptions from provider implementations propagate to the caller.
        /// </remarks>
        public ImageFormat? Detect(ReadOnlySpan<byte> header)
        {
            (IImageFormatDetector Detector, int HeaderSize)[] snapshot;
            
            lock (_lockSync)
            {
                snapshot = _detectors.ToArray();
            }
            
            foreach ((IImageFormatDetector detector, int headerSize) in snapshot)
            {
                if (header.Length >= headerSize && detector.Detect(header) is { } format)
                    return format;
            }

            return null;
        }

        /// <summary>
        /// Case-insensitive format lookup.
        /// </summary>
        public bool TryGetDecoder(string formatName, [NotNullWhen(true)] out IImageDecoder? decoder)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(formatName);
            
            lock (_lockSync)
            {
                return _decoders.TryGetValue(formatName.Trim(), out decoder);
            }
        }

        /// <summary>
        /// Case-insensitive format lookup.
        /// </summary>
        public bool TryGetEncoder(string formatName, [NotNullWhen(true)] out IImageEncoder? encoder)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(formatName);
            
            lock (_lockSync)
            {
                return _encoders.TryGetValue(formatName.Trim(), out encoder);
            }
        }
    }
}
