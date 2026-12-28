namespace JudgingEyes.Image4Net.Codecs
{
    /// <summary>
    /// Identification and decoding options.
    /// </summary>
    public sealed record DecoderOptions
    {
        private ImageConfiguration _configuration = ImageConfiguration.Default;

        public ImageConfiguration Configuration { get => _configuration; init => _configuration = value ?? throw new ArgumentNullException(nameof(value)); }
    }
}
