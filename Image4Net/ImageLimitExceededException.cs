namespace JudgingEyes.Image4Net
{
    /// <summary>
    /// Image resource limit exceeded.
    /// </summary>
    public sealed class ImageLimitExceededException : ImageException
    {
        public string Resource { get; }

        public long Limit { get; }

        //includes current shared usage
        public long Requested { get; }

        /// <summary>
        /// Limit and requested amount use the same units.
        /// </summary>
        public ImageLimitExceededException(string resource, long limit, long requested) 
            : base($"The requested {resource} ({requested}) exceeds the configured limit ({limit}).")
        {
            Resource = resource;
            Limit = limit;
            Requested = requested;
        }
    }
}
