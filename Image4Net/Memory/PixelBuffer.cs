using System.Buffers;
using System.Runtime.CompilerServices;

namespace JudgingEyes.Image4Net.Memory
{
    internal sealed class PixelBuffer<TPixel> : IDisposable where TPixel : unmanaged
    {
        private readonly IMemoryOwner<TPixel> _owner;
        private readonly MemoryReservation _reservation;
        private readonly MemoryReservation? _paddingReservation;
        private bool _disposed;

        internal Memory<TPixel> Memory { get; }

        private PixelBuffer(IMemoryOwner<TPixel> owner, MemoryReservation reservation, MemoryReservation? paddingReservation, int length)
        {
            _owner = owner;
            _reservation = reservation;
            _paddingReservation = paddingReservation;
            Memory = owner.Memory[..length];
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            try
            {
                try { _owner.Memory.Span.Clear(); }
                finally { _owner.Dispose(); }
            }
            finally
            {
                _paddingReservation?.Dispose();
                _reservation.Dispose();
            }
        }

        internal static PixelBuffer<TPixel> Allocate(int length, ImageConfiguration configuration)
        {
            long requestedBytes = checked((long)length * Unsafe.SizeOf<TPixel>());
            MemoryReservation reservation = configuration.MemoryBudget.Reserve(requestedBytes);
            IMemoryOwner<TPixel>? owner = null;
            MemoryReservation? paddingReservation = null;
            try
            {
                owner = configuration.MemoryAllocator.Allocate<TPixel>(length);
                if (owner.Memory.Length < length)
                    throw new InvalidOperationException("The pixel allocator returned less memory than requested.");
                long actualBytes = checked((long)owner.Memory.Length * Unsafe.SizeOf<TPixel>());
                if (actualBytes > requestedBytes)
                    paddingReservation = configuration.MemoryBudget.Reserve(actualBytes - requestedBytes);
                owner.Memory.Span.Clear();
                return new PixelBuffer<TPixel>(owner, reservation, paddingReservation, length);
            }
            catch
            {
                try
                {
                    if (owner is not null)
                    {
                        try { owner.Memory.Span.Clear(); }
                        finally { owner.Dispose(); }
                    }
                }
                finally
                {
                    paddingReservation?.Dispose();
                    reservation.Dispose();
                }

                throw;
            }
        }
    }
}
