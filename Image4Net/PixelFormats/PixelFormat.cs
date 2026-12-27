namespace JudgingEyes.Image4Net.PixelFormats
{
    /// <summary>
    /// Packed layout, independent of color space and alpha interpretation.
    /// </summary>
    public readonly record struct PixelFormat
    {
        public string Name { get; }

        public int BytesPerPixel { get; }

        public int ChannelCount { get; }

        public int BitsPerChannel { get; }

        public PixelChannelOrder ChannelOrder { get; }

        public PixelComponentType ComponentType { get; }

        /// <summary>
        /// Requires equally sized, byte-aligned channels.
        /// </summary>
        public PixelFormat(string name, int bytesPerPixel, int channelCount, int bitsPerChannel, PixelChannelOrder channelOrder, PixelComponentType componentType)
        {
            ValidateArguments(name, bytesPerPixel, channelCount, bitsPerChannel, channelOrder, componentType);
            Name = name;
            BytesPerPixel = bytesPerPixel;
            ChannelCount = channelCount;
            BitsPerChannel = bitsPerChannel;
            ChannelOrder = channelOrder;
            ComponentType = componentType;
        }

        /// <summary>
        /// Rejects invalid and default layouts.
        /// </summary>
        public void Validate()
        {
            ValidateArguments(Name, BytesPerPixel, ChannelCount, BitsPerChannel, ChannelOrder, ComponentType);
        }

        private static void ValidateArguments(string name, int bytesPerPixel, int channelCount, int bitsPerChannel, PixelChannelOrder channelOrder, PixelComponentType componentType)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bytesPerPixel);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(channelCount);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bitsPerChannel);
            if (!Enum.IsDefined(channelOrder))
                throw new ArgumentOutOfRangeException(nameof(channelOrder));
            if (!Enum.IsDefined(componentType))
                throw new ArgumentOutOfRangeException(nameof(componentType));
            int expectedChannels = channelOrder switch
            {
                PixelChannelOrder.Gray => 1,
                PixelChannelOrder.RGB => 3,
                _ => 4
            };
            if (channelCount != expectedChannels)
                throw new ArgumentException("The channel count must match the channel order.", nameof(channelCount));
            if (bitsPerChannel % 8 != 0 || (long)channelCount * bitsPerChannel != (long)bytesPerPixel * 8)
                throw new ArgumentException("Components must be byte-aligned and fill the pixel layout exactly.", nameof(bitsPerChannel));
            if (componentType == PixelComponentType.Float && bitsPerChannel is not (16 or 32 or 64))
                throw new ArgumentOutOfRangeException(nameof(bitsPerChannel), "Floating-point channels must contain 16, 32, or 64 bits.");
        }
    }
}
