namespace JudgingEyes.Image4Net.Memory
{
    /// <summary>
    /// Shared memory reservation.
    /// </summary>
    public sealed class MemoryReservation : IDisposable
    {
        private MemoryBudget? _budget;

        public long ByteCount { get; }

        internal MemoryReservation(MemoryBudget budget, long byteCount)
        {
            _budget = budget;
            ByteCount = byteCount;
        }

        /// <summary>
        /// Releases the reservation once.
        /// </summary>
        public void Dispose()
        {
            Interlocked.Exchange(ref _budget, null)?.Release(ByteCount);
        }
    }
}
