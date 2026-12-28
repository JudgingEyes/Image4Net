namespace JudgingEyes.Image4Net.Codecs
{
    /// <summary>
    /// Encoding options.
    /// </summary>
    public sealed record EncoderOptions
    {
        private ImageConfiguration _configuration = ImageConfiguration.Default;

        public ImageConfiguration Configuration { get => _configuration; init => _configuration = value ?? throw new ArgumentNullException(nameof(value)); }
    }
}
