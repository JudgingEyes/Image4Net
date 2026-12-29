namespace JudgingEyes.Image4Net.Memory
{
    /// <summary>
    /// Shared memory reservation.
    /// </summary>
    /// <remarks>
    /// Keep it strongly reachable until the last use of the reserved memory. Use a using scope,
    /// or GC.KeepAlive(reservation) after that use when needed. If abandoned without Dispose,
    /// accounting is released when the garbage collector finalizes it, at an unpredictable time.
    /// Finalization tracks this reservation, not aliases of its buffer, and does not dispose or
    /// clear an allocator owner.
    /// </remarks>
    public sealed class MemoryReservation : IDisposable
    {
        private MemoryBudget? _budget;

        public long ByteCount { get; }

        internal MemoryReservation(MemoryBudget budget, long byteCount)
        {
            _budget = budget;
            ByteCount = byteCount;
        }

        ~MemoryReservation()
        {
            Release();
        }

        /// <summary>
        /// Releases the reservation once.
        /// </summary>
        public void Dispose()
        {
            Release();
            GC.SuppressFinalize(this);
        }

        private void Release()
        {
            Interlocked.Exchange(ref _budget, null)?.Release(ByteCount);
        }
    }
}
