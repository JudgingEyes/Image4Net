using System.Buffers;

namespace JudgingEyes.Image4Net.Memory
{
    /// <summary>
    /// Shared managed pool allocator.
    /// </summary>
    public sealed class PooledPixelMemoryAllocator : IPixelMemoryAllocator
    {
        public static PooledPixelMemoryAllocator Shared { get; } = new();

        /// <summary>
        /// Rents an owned pixel buffer.
        /// </summary>
        /// <typeparam name="TPixel">Pixel storage type.</typeparam>
        /// <param name="minimumLength">Minimum pixel count.</param>
        /// <returns>Owned buffer; capacity may exceed the request.</returns>
        public IMemoryOwner<TPixel> Allocate<TPixel>(int minimumLength)
            where TPixel : unmanaged
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minimumLength);
            return MemoryPool<TPixel>.Shared.Rent(minimumLength);
        }
    }
}
