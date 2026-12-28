using System.Buffers;

namespace JudgingEyes.Image4Net.Memory
{
    /// <summary>
    /// Allocates contiguous pixel buffers.
    /// </summary>
    public interface IPixelMemoryAllocator
    {
        IMemoryOwner<TPixel> Allocate<TPixel>(int minimumLength) where TPixel : unmanaged;
    }
}
