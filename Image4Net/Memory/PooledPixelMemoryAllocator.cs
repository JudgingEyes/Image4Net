using System.Buffers;
using System.Runtime.CompilerServices;

namespace JudgingEyes.Image4Net.Memory
{
    /// <summary>
    /// Managed allocator: small buffers are pooled, large ones are allocated at the exact size.
    /// </summary>
    public sealed class PooledPixelMemoryAllocator : IPixelMemoryAllocator
    {
        //the pool rounds up to a power of two, too wasteful above this size
        private const int _maxPooledBytes = 8 * 1024 * 1024;

        public static PooledPixelMemoryAllocator Shared { get; } = new();

        /// <summary>
        /// Allocates an owned pixel buffer; its content is not initialized.
        /// </summary>
        /// <typeparam name="TPixel">Pixel storage type.</typeparam>
        /// <param name="minimumLength">Minimum pixel count.</param>
        /// <returns>Owned buffer; capacity may exceed the request.</returns>
        public IMemoryOwner<TPixel> Allocate<TPixel>(int minimumLength) where TPixel : unmanaged
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minimumLength);

            if ((long)minimumLength * Unsafe.SizeOf<TPixel>() > _maxPooledBytes)
                return new ArrayOwner<TPixel>(minimumLength);

            return MemoryPool<TPixel>.Shared.Rent(minimumLength);
        }

        private sealed class ArrayOwner<TPixel> : IMemoryOwner<TPixel> where TPixel : unmanaged
        {
            private TPixel[]? _pixels;

            public Memory<TPixel> Memory { get => _pixels ?? throw new ObjectDisposedException(nameof(ArrayOwner<TPixel>)); }

            public ArrayOwner(int length)
            {
                _pixels = GC.AllocateUninitializedArray<TPixel>(length);
            }

            public void Dispose()
            {
                _pixels = null;
            }
        }
    }
}
