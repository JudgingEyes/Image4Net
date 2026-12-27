namespace JudgingEyes.Image4Net.Color
{
    /// <summary>
    /// Color interpretation, independent of pixel storage.
    /// </summary>
    public sealed record ImageColorInfo
    {
        public static ImageColorInfo Unspecified { get; } = new("Unspecified", "Unspecified");

        public static ImageColorInfo Srgb { get; } = new("sRGB", "sRGB");

        public static ImageColorInfo LinearSrgb { get; } = new("sRGB", "Linear");

        public string ColorSpace { get; }

        public string TransferFunction { get; }

        public ImageColorInfo(string colorSpace, string transferFunction)
        {
            ColorSpace = colorSpace;
            TransferFunction = transferFunction;
        }
    }
}
