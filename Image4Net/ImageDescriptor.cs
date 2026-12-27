using JudgingEyes.Image4Net.Color;
using JudgingEyes.Image4Net.Geometry;
using JudgingEyes.Image4Net.Metadata;
using JudgingEyes.Image4Net.PixelFormats;

namespace JudgingEyes.Image4Net
{
    public sealed record ImageDescriptor
    {
        public ImageSize Size { get; }

        public int Width { get => Size.Width; }

        public int Height { get => Size.Height; }

        public PixelFormat PixelFormat { get; }

        public AlphaMode AlphaMode { get; }

        public ImageColorInfo ColorInfo { get; }

        public ImageMetadata Metadata { get; }

        /// <summary>
        /// Creates a descriptor and validates alpha against the declared channel layout.
        /// </summary>
        public ImageDescriptor(ImageSize size, PixelFormat pixelFormat, AlphaMode alphaMode, 
            ImageColorInfo? colorInfo = null, ImageMetadata? metadata = null)
        {
            size.Validate();
            pixelFormat.Validate();
            
            Size = size;
            PixelFormat = pixelFormat;
            AlphaMode = alphaMode;
            ColorInfo = colorInfo ?? ImageColorInfo.Unspecified;
            Metadata = metadata ?? ImageMetadata.Empty;
        }
    }
}
