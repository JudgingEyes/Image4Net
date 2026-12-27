using System.Collections.ObjectModel;

namespace JudgingEyes.Image4Net.Metadata
{
    public sealed class ImageMetadata
    {
        public static ImageMetadata Empty { get; } = new();

        public IReadOnlyDictionary<string, string> Properties { get; }

        /// <summary>
        /// Copies properties; keys are ordinal and case-sensitive.
        /// </summary>
        public ImageMetadata(IEnumerable<KeyValuePair<string, string>>? properties = null)
        {
            Dictionary<string, string> copy = new(StringComparer.Ordinal);
            if (properties is not null)
            {
                foreach ((string key, string value) in properties)
                {
                    copy.Add(key, value);
                }
            }

            Properties = new ReadOnlyDictionary<string, string>(copy);
        }

        /// <summary>
        /// Returns a copy with the property added or replaced.
        /// </summary>
        public ImageMetadata WithProperty(string key, string value)
        {
            Dictionary<string, string> copy = new(Properties, StringComparer.Ordinal) { [key] = value };
            return new ImageMetadata(copy);
        }
    }
}
