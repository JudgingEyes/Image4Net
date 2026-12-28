namespace JudgingEyes.Image4Net.Memory
{
    /// <summary>
    /// Thread-safe budget for live pixel storage, in bytes.
    /// </summary>
    /// <remarks>
    /// Pool retention, managed object overhead and codec working memory are outside this budget.
    /// </remarks>
    public sealed class MemoryBudget
    {
        private long _usedBytes;

        public long LimitBytes { get; }

        public long UsedBytes { get => Interlocked.Read(ref _usedBytes); }

        public MemoryBudget(long limitBytes)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limitBytes);
            LimitBytes = limitBytes;
        }

        /// <summary>
        /// Reserves bytes until the reservation is disposed.
        /// </summary>
        public MemoryReservation Reserve(long byteCount)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(byteCount);
            while (true)
            {
                long current = Interlocked.Read(ref _usedBytes);
                if (byteCount > LimitBytes - current)
                {
                    long requested = current > long.MaxValue - byteCount ? long.MaxValue : current + byteCount;
                    throw new ImageLimitExceededException("live pixel bytes", LimitBytes, requested);
                }

                if (Interlocked.CompareExchange(ref _usedBytes, current + byteCount, current) == current)
                    return new MemoryReservation(this, byteCount);
            }
        }

        internal void Release(long byteCount)
        {
            Interlocked.Add(ref _usedBytes, -byteCount);
        }
    }
}
