using System.Buffers;
using JudgingEyes.Image4Net.Codecs;
using JudgingEyes.Image4Net.Memory;

namespace JudgingEyes.Image4Net
{
    /// <summary>
    /// Immutable settings and shared, thread-safe services.
    /// </summary>
    public sealed class ImageConfiguration
    {
        public static ImageConfiguration Default { get; } = new();

        public ImageLimits Limits { get; }

        public MemoryBudget MemoryBudget { get; }

        //not charged to the budget when called directly, use Allocate
        public IPixelMemoryAllocator MemoryAllocator { get; }

        //empty by default
        public CodecRegistry Codecs { get; }

        /// <summary>
        /// Reuse the configuration to share its budget and codecs.
        /// </summary>
        public ImageConfiguration(ImageLimits? limits = null, MemoryBudget? memoryBudget = null,
            IPixelMemoryAllocator? memoryAllocator = null, CodecRegistry? codecs = null)
        {
            Limits = limits ?? new ImageLimits();
            MemoryBudget = memoryBudget ?? new MemoryBudget(512L * 1024 * 1024);
            MemoryAllocator = memoryAllocator ?? PooledPixelMemoryAllocator.Shared;
            Codecs = codecs ?? new CodecRegistry();
        }

        /// <summary>
        /// Allocates zeroed working memory with a shared budget reservation.
        /// </summary>
        /// <remarks>
        /// Keep the returned owner strongly reachable and undisposed until all borrowed Memory
        /// and Span use ends. Use a using scope, or GC.KeepAlive(owner) after the last borrowed use.
        /// Aliases do not retain the owner or its reservation; abandonment can release the budget
        /// while aliases still reference the buffer. Dispose explicitly to clear and release it.
        /// </remarks>
        /// <param name="length">Exact element count.</param>
        /// <exception cref="ImageLimitExceededException">The budget cannot cover the request.</exception>
        public IMemoryOwner<T> Allocate<T>(int length) where T : unmanaged
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
            return PixelBuffer<T>.Allocate(length, this);
        }
    }
}
