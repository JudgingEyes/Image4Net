using System.Collections.ObjectModel;

namespace JudgingEyes.Image4Net.Codecs
{
    /// <summary>
    /// File format metadata, independent of codecs.
    /// </summary>
    public sealed class ImageFormat
    {
        //lowercase
        public string Name { get; }

        //lowercase
        public string MimeType { get; }

        //lowercase, no leading dots
        public IReadOnlyList<string> Extensions { get; }

        /// <summary>
        /// Normalizes metadata and copies extensions.
        /// </summary>
        /// <param name="name">Identifier, e.g. <c>png</c>.</param>
        /// <param name="mimeType">MIME type.</param>
        /// <param name="extensions">Optional leading dot.</param>
        public ImageFormat(string name, string mimeType, params string[] extensions)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(mimeType);
            ArgumentNullException.ThrowIfNull(extensions);

            Name = name.Trim().ToLowerInvariant();
            MimeType = mimeType.Trim().ToLowerInvariant();
            
            if (Name.Any(char.IsWhiteSpace))
                throw new ArgumentException("The format identifier cannot contain whitespace.", nameof(name));
            
            int separator = MimeType.IndexOf('/');
            
            if (separator <= 0 || separator == MimeType.Length - 1 || MimeType.LastIndexOf('/') != separator || MimeType.Any(char.IsWhiteSpace))
                throw new ArgumentException("A MIME type must contain a type and subtype separated by '/'.", nameof(mimeType));
            
            if (extensions.Length == 0)
                throw new ArgumentException("At least one filename extension is required.", nameof(extensions));
            
            List<string> normalized = new(extensions.Length);
            
            foreach (string extension in extensions)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(extension, nameof(extensions));
                
                string value = extension.Trim();
                
                if (value.StartsWith('.'))
                    value = value[1..];
                
                if (value.Length == 0 || !value.All(char.IsAsciiLetterOrDigit))
                    throw new ArgumentException("Extensions must contain only ASCII letters and digits, with an optional leading dot.", nameof(extensions));
                
                value = value.ToLowerInvariant();
                
                if (!normalized.Contains(value, StringComparer.Ordinal))
                    normalized.Add(value);
            }

            Extensions = new ReadOnlyCollection<string>(normalized);
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
