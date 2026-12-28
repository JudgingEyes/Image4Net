namespace JudgingEyes.Image4Net
{
    /// <summary>
    /// Base raster identity and lifetime.
    /// </summary>
    /// <remarks>
    /// Pixel access, processing and disposal must be synchronized by the caller.
    /// </remarks>
    public abstract class Image : IDisposable
    {
        private int _disposed;

        public ImageDescriptor Descriptor { get; }

        public ImageConfiguration Configuration { get; }

        public int Width { get => Descriptor.Width; }

        public int Height { get => Descriptor.Height; }

        public bool IsDisposed { get => Volatile.Read(ref _disposed) != 0; }

        protected Image(ImageDescriptor descriptor, ImageConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(descriptor);
            ArgumentNullException.ThrowIfNull(configuration);
            Descriptor = descriptor;
            Configuration = configuration;
        }

        /// <summary>
        /// Releases resources; repeated calls are safe.
        /// </summary>
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
                DisposeCore();
            GC.SuppressFinalize(this);
        }

        protected void ThrowIfDisposed()
        {
            ObjectDisposedException.ThrowIf(IsDisposed, this);
        }

        //called once
        protected abstract void DisposeCore();
    }
}
