namespace JudgingEyes.Image4Net.Color
{
    /// <summary>
    /// Color interpretation, independent of pixel storage.
    /// </summary>
    /// <remarks>
    /// Descriptive only; no pixel conversion or ICC transform.
    /// </remarks>
    public sealed record ImageColorInfo
    {
        public static ImageColorInfo Unspecified { get; } = new("Unspecified", "Unspecified");

        public static ImageColorInfo Srgb { get; } = new("sRGB", "sRGB");

        public static ImageColorInfo LinearSrgb { get; } = new("sRGB", "Linear");

        public string ColorSpace { get; }

        public string TransferFunction { get; }

        public ImageColorInfo(string colorSpace, string transferFunction)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(colorSpace);
            ArgumentException.ThrowIfNullOrWhiteSpace(transferFunction);

            ColorSpace = colorSpace;
            TransferFunction = transferFunction;
        }
    }
}
