namespace JudgingEyes.Image4Net.Memory
{
    /// <summary>
    /// Thread-safe accounting for reserved pixel and working-memory capacity, in bytes.
    /// </summary>
    /// <remarks>
    /// Images and memory owners must remain strongly reachable and undisposed through all borrowed
    /// Memory and Span use. Finalization follows reservation reachability, not aliased buffers;
    /// this is not a hard ceiling on live buffer bytes or process RAM. Pool retention and managed
    /// object overhead are outside this budget. Working memory counts only when it comes from
    /// ImageConfiguration.Allocate.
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
        /// Reserves bytes until the reservation is disposed or finalized after abandonment.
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
