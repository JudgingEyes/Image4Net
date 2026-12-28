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
    }
}
