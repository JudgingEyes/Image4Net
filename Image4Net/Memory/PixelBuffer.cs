using System.Buffers;
using System.Runtime.CompilerServices;

namespace JudgingEyes.Image4Net.Memory
{
    internal sealed class PixelBuffer<TPixel> : IMemoryOwner<TPixel> where TPixel : unmanaged
    {
        private readonly MemoryReservation _reservation;
        private readonly MemoryReservation? _paddingReservation;
        //null when disposed
        private IMemoryOwner<TPixel>? _owner;
        private Memory<TPixel> _memory;

        public Memory<TPixel> Memory
        {
            get
            {
                ObjectDisposedException.ThrowIf(_owner is null, this);
                return _memory;
            }
        }

        private PixelBuffer(IMemoryOwner<TPixel> owner, MemoryReservation reservation, MemoryReservation? paddingReservation, int length)
        {
            _owner = owner;
            _reservation = reservation;
            _paddingReservation = paddingReservation;
            _memory = owner.Memory[..length];
        }

        public void Dispose()
        {
            IMemoryOwner<TPixel>? owner = Interlocked.Exchange(ref _owner, null);

            if (owner is null)
                return;

            //a disposed image must not keep the buffer reachable
            _memory = default;

            try
            {
                try { owner.Memory.Span.Clear(); }
                finally { owner.Dispose(); }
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
