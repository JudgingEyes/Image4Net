namespace JudgingEyes.Image4Net.PixelFormats
{
    /// <summary>
    /// Unmanaged pixel layout.
    /// </summary>
    /// <typeparam name="TSelf">The implementing pixel type.</typeparam>
    public interface IPixel<TSelf> where TSelf : unmanaged, IPixel<TSelf>
    {
        static abstract PixelFormat Format { get; }
    }
}
