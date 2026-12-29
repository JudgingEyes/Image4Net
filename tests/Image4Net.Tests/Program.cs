using System.Buffers;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using JudgingEyes.Image4Net;
using JudgingEyes.Image4Net.Codecs;
using JudgingEyes.Image4Net.Color;
using JudgingEyes.Image4Net.Geometry;
using JudgingEyes.Image4Net.Memory;
using JudgingEyes.Image4Net.Metadata;
using JudgingEyes.Image4Net.PixelFormats;

return await CoreTests.RunAsync();
internal static class CoreTests
{
    public static async Task<int> RunAsync()
    {
        (string Name, Func<Task> Test)[] tests =
            [("Image dimensions reject empty and negative sizes", Sync(InvalidSizes)),
            ("Pixel count uses 64-bit arithmetic", Sync(LargePixelCount)),
            ("Regions reject overflow and out-of-bounds coordinates", Sync(RegionBounds)),
            ("Packed pixel sizes match their format declarations", Sync(PackedPixels)),
            ("Descriptors reject incompatible alpha and pixel storage", Sync(DescriptorValidation)),
            ("Metadata copies input and preserves immutable snapshots", Sync(MetadataSnapshots)),
            ("New rasters clear rented memory and hide row padding", Sync(ClearedPaddedRaster)),
            ("Pixel access validates coordinates", Sync(PixelBounds)),
            ("Clone owns independent storage", Sync(CloneIsolation)),
            ("Region reads honor origin and destination padding", RegionReadAsync),
            ("Region writes honor origin and source padding", RegionWriteAsync),
            ("Invalid region buffers do not mutate a raster", InvalidRegionBuffersAsync),
            ("Pre-canceled transfers preserve destination pixels", CanceledTransfersAsync),
            ("Disposal clears storage and returns memory reservations once", Sync(Disposal)),
            ("Disposed images reject pixel and region access", DisposedAccessAsync),
            ("Shared budgets constrain multiple live images", Sync(SharedBudget)),
            ("Actual allocator capacity is charged to the budget", Sync(ActualCapacity)),
            ("Excess allocator capacity rolls back a failed allocation", Sync(CapacityLimitRollback)),
            ("Allocator failure rolls back the initial reservation", Sync(AllocatorFailureRollback)),
            ("Undersized allocator memory is cleared and released", Sync(UndersizedAllocatorRollback)),
            ("Image limits reject dimensions before allocating", Sync(DimensionLimit)),
            ("Memory reservations release once and reject invalid requests", Sync(ReservationLifecycle)),
            ("Shared memory reservations are safe under concurrent use", ConcurrentReservationsAsync),
            ("Image formats normalize and copy filename extensions", Sync(FormatMetadata)),
            ("Detection honors registration order and minimum header sizes", Sync(FormatDetection)),
            ("Codec registration rejects duplicates and resolves names", Sync(CodecRegistration)),
            ("Abandoned images return their budget after collection", Sync(AbandonedImages)),
            ("Live images retain their borrowed row storage through collection", Sync(LiveImageStorage)),
            ("Disposed images do not keep their buffer reachable", Sync(DisposedBufferCollection)),
            ("Large buffers are charged at their exact size", Sync(ExactLargeBuffers)),
            ("Working memory is cleared, exact and charged to the budget", Sync(WorkingMemory)),
            ("Live working memory owners retain borrowed storage through collection", Sync(LiveWorkingMemoryStorage)),
            ("Working memory rejects requests over the budget", Sync(WorkingMemoryLimit)),
            ("Pixel conversions keep channels and handle missing alpha", Sync(PixelConversions)),
            ("Gray16 row narrowing matches normalized conversions", Sync(Gray16RowNarrowing)),
            ("Neutral colors survive every grayscale conversion", Sync(NeutralGrayscale)),
            ("Grayscale uses BT.709 weights", Sync(GrayscaleWeights)),
            ("Grayscale ignores every alpha value", Sync(GrayscaleAlpha)),
            ("Grayscale agrees across packed and normalized inputs", Sync(GrayscaleConversionPaths)),
            ("Grayscale rounds on either side of quantization midpoints", Sync(GrayscaleRounding)),
            ("Vector conversions are lossless and clamp out-of-range values", Sync(VectorConversions)),
            ("Vector channels normalize NaN, infinity and out-of-range values consistently", Sync(NormalizedVectorChannels)),
            ("Row conversion validates length and keeps extra pixels", Sync(RowConversion)),];

        int failures = 0;
        foreach (var (name, test) in tests)
        {
            try
            {
                await test();
                Console.WriteLine($"PASS {name}");
            }
            catch (Exception exception)
            {
                failures++;
                Console.Error.WriteLine($"FAIL {name}: {exception}");
            }
        }

        Console.WriteLine($"{tests.Length - failures}/{tests.Length} checks passed.");
        return failures == 0 ? 0 : 1;
    }

    private static Func<Task> Sync(Action test)
    {
        return () =>
        {
            test();
            return Task.CompletedTask;
        };
    }

    private static void InvalidSizes()
    {
        Throws<ArgumentOutOfRangeException>(() => _ = new ImageSize(0, 1));
        Throws<ArgumentOutOfRangeException>(() => _ = new ImageSize(1, -1));
        Throws<ArgumentOutOfRangeException>(() => default(ImageSize).Validate());
        Throws<ArgumentOutOfRangeException>(() => _ = new Image<Gray8>(0, 1));
    }

    private static void LargePixelCount()
    {
        //2.500.000.000             //50.000, 50.000
        Equal(2500000000L, new ImageSize(50000, 50000).PixelCount);
    }

    private static void RegionBounds()
    {
        var size = new ImageSize(8, 6);
        PixelRegion.FromSize(size).ValidateWithin(size);
        new PixelRegion(7, 5, 1, 1).ValidateWithin(size);
        Throws<ArgumentOutOfRangeException>(() => _ = new PixelRegion(-1, 0, 1, 1));
        Throws<ArgumentOutOfRangeException>(() => _ = new PixelRegion(0, 0, 0, 1));
        Throws<ArgumentOutOfRangeException>(() => _ = new PixelRegion(int.MaxValue, 0, 1, 1));
        Throws<ArgumentOutOfRangeException>(() => new PixelRegion(7, 5, 2, 1).ValidateWithin(size));
        Throws<ArgumentOutOfRangeException>(() => default(PixelRegion).ValidateWithin(size));
    }

    private static void PackedPixels()
    {
        Equal(1, Marshal.SizeOf<Gray8>());
        Equal(2, Marshal.SizeOf<Gray16>());
        Equal(3, Marshal.SizeOf<Rgb24>());
        Equal(4, Marshal.SizeOf<Rgba32>());
        Equal(4, Marshal.SizeOf<Bgra32>());
        Equal(Marshal.SizeOf<Gray8>(), Gray8.Format.BytesPerPixel);
        Equal(Marshal.SizeOf<Gray16>(), Gray16.Format.BytesPerPixel);
        Equal(Marshal.SizeOf<Rgb24>(), Rgb24.Format.BytesPerPixel);
        Equal(Marshal.SizeOf<Rgba32>(), Rgba32.Format.BytesPerPixel);
        Equal(Marshal.SizeOf<Bgra32>(), Bgra32.Format.BytesPerPixel);
        Equal((byte)255, new Rgba32(1, 2, 3).A);
        Equal((byte)255, new Bgra32(1, 2, 3).A);
        var pixel = new Rgba32(1, 2, 3, 4);
        SequenceEqual(new byte[] { 1, 2, 3, 4 }, MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref pixel, 1)).ToArray());
    }

    private static void ClearedPaddedRaster()
    {
        var allocator = new TrackingAllocator();
        var budget = new MemoryBudget(1024);
        using var image = new Image<Gray8>(3, 2, Configuration(allocator, budget), stridePixels: 5);
        Equal(5, image.StridePixels);
        Equal(3, image.GetPixelRowSpan(0).Length);
        Equal(10L, budget.UsedBytes);
        for (int y = 0; y < 2; y++)
        {
            foreach (var pixel in image.GetPixelRowSpan(y)) Equal(default(Gray8), pixel);
        }
    }

    private static void DescriptorValidation()
    {
        var size = new ImageSize(2, 2);
        Throws<ArgumentException>(() => _ = new ImageDescriptor(size, Gray8.Format, AlphaMode.Straight));
        Throws<ArgumentException>(() => _ = new ImageDescriptor(size, Rgba32.Format, AlphaMode.None));
        var rgb = new ImageDescriptor(size, Rgb24.Format, AlphaMode.None);
        Throws<ArgumentException>(() => _ = new Image<Rgba32>(rgb));
        Throws<ArgumentException>(() => _ = new Image<InvalidStoragePixel>(1, 1));
        using var image = new Image<Rgba32>(new ImageDescriptor(size, Rgba32.Format, AlphaMode.Premultiplied, ImageColorInfo.LinearSrgb));
        Equal(AlphaMode.Premultiplied, image.Descriptor.AlphaMode);
        Equal(ImageColorInfo.LinearSrgb, image.Descriptor.ColorInfo);
    }

    private static void MetadataSnapshots()
    {
        var input = new Dictionary<string, string> { ["Author"] = "JudgingEyes" };
        var first = new ImageMetadata(input);
        input["Author"] = "changed";
        var second = first.WithProperty("Author", "Image4Net");
        Equal("JudgingEyes", first.Properties["Author"]);
        Equal("Image4Net", second.Properties["Author"]);
        Equal(0, ImageMetadata.Empty.Properties.Count);
    }

    private static void PixelBounds()
    {
        using var image = new Image<Gray8>(3, 2);
        Throws<ArgumentOutOfRangeException>(() => _ = image[-1, 0]);
        Throws<ArgumentOutOfRangeException>(() => image[3, 0] = default);
        Throws<ArgumentOutOfRangeException>(() => _ = image[0, 2]);
        Throws<ArgumentOutOfRangeException>(() => image.GetPixelRowSpan(-1));
        Throws<ArgumentOutOfRangeException>(() => image.GetPixelRowSpan(2));
    }

    private static void CloneIsolation()
    {
        using var source = new Image<Rgba32>(2, 2);
        source.Fill(new Rgba32(1, 2, 3, 4));
        using var clone = source.Clone();
        Equal(source.Descriptor, clone.Descriptor);
        Equal(source[1, 1], clone[1, 1]);
        clone[1, 1] = new Rgba32(5, 6, 7, 8);
        Equal(new Rgba32(1, 2, 3, 4), source[1, 1]);
        source.Dispose();
        Equal(new Rgba32(5, 6, 7, 8), clone[1, 1]);
    }

    private static async Task RegionReadAsync()
    {
        using var image = NumberedRaster();
        Rgba32 sentinel = new(99, 99, 99, 99);
        Rgba32[] destination = Enumerable.Repeat(sentinel, 8).ToArray();
        await image.ReadRegionAsync(new PixelRegion(1, 1, 2, 2), destination, 4);
        Equal(new Rgba32(5, 0, 0), destination[0]);
        Equal(new Rgba32(6, 0, 0), destination[1]);
        Equal(sentinel, destination[2]);
        Equal(sentinel, destination[3]);
        Equal(new Rgba32(9, 0, 0), destination[4]);
        Equal(new Rgba32(10, 0, 0), destination[5]);
        Equal(sentinel, destination[6]);
        Equal(sentinel, destination[7]);
    }

    private static async Task RegionWriteAsync()
    {
        using var image = NumberedRaster();
        Rgba32[] source = [new(20, 0, 0), new(21, 0, 0), new(255, 0, 0), new(22, 0, 0), new(23, 0, 0)];
        await image.WriteRegionAsync(new PixelRegion(1, 1, 2, 2), source, 3);
        Equal(new Rgba32(20, 0, 0), image[1, 1]);
        Equal(new Rgba32(21, 0, 0), image[2, 1]);
        Equal(new Rgba32(22, 0, 0), image[1, 2]);
        Equal(new Rgba32(23, 0, 0), image[2, 2]);
        Equal(new Rgba32(4, 0, 0), image[0, 1]);
        Equal(new Rgba32(7, 0, 0), image[3, 1]);
    }

    private static async Task InvalidRegionBuffersAsync()
    {
        using var image = NumberedRaster();
        var region = new PixelRegion(1, 0, 2, 2);
        await ThrowsAsync<ArgumentException>(() => image.ReadRegionAsync(region, new Rgba32[2], 2));
        await ThrowsAsync<ArgumentException>(() => image.WriteRegionAsync(region, new Rgba32[2], 2));
        await ThrowsAsync<ArgumentOutOfRangeException>(() => image.ReadRegionAsync(region, new Rgba32[8], 1));
        Equal(new Rgba32(1, 0, 0), image[1, 0]);
        Equal(new Rgba32(5, 0, 0), image[1, 1]);
    }

    private static async Task CanceledTransfersAsync()
    {
        using var image = NumberedRaster();
        Rgba32[] destination = [new(50, 0, 0)];
        var token = new CancellationToken(canceled: true);
        await ThrowsAsync<OperationCanceledException>(() => image.ReadRegionAsync(new PixelRegion(0, 0, 1, 1), destination, 1, token));
        await ThrowsAsync<OperationCanceledException>(() => image.WriteRegionAsync(new PixelRegion(0, 0, 1, 1), destination, 1, token));
        Equal(new Rgba32(50, 0, 0), destination[0]);
        Equal(new Rgba32(0, 0, 0), image[0, 0]);
    }

    private static void Disposal()
    {
        var allocator = new TrackingAllocator();
        var budget = new MemoryBudget(1024);
        var image = new Image<Gray8>(4, 4, Configuration(allocator, budget));
        image.Fill(new Gray8(127));
        image.Dispose();
        image.Dispose();
        True(image.IsDisposed);
        Equal(0L, budget.UsedBytes);
        Equal(1, allocator.DisposalCount);
        True(allocator.ClearedOnDisposal);
    }

    private static async Task DisposedAccessAsync()
    {
        var image = new Image<Gray8>(1, 1);
        image.Dispose();
        Throws<ObjectDisposedException>(() => _ = image[0, 0]);
        Throws<ObjectDisposedException>(() => image.GetPixelRowSpan(0));
        Throws<ObjectDisposedException>(() => image.Fill(default));
        Throws<ObjectDisposedException>(() => image.Clone());
        await ThrowsAsync<ObjectDisposedException>(() => image.ReadRegionAsync(new PixelRegion(0, 0, 1, 1), new Gray8[1], 1));
        await ThrowsAsync<ObjectDisposedException>(() => image.WriteRegionAsync(new PixelRegion(0, 0, 1, 1), new Gray8[1], 1));
    }

    private static void SharedBudget()
    {
        var allocator = new TrackingAllocator();
        var budget = new MemoryBudget(16);
        var configuration = Configuration(allocator, budget);
        using (var first = new Image<Gray8>(4, 4, configuration))
        {
            Throws<ImageLimitExceededException>(() => _ = new Image<Gray8>(1, 1, configuration));
            Equal(16L, budget.UsedBytes);
            Equal(1, allocator.AllocationCount);
        }

        using var second = new Image<Gray8>(2, 2, configuration);
        Equal(4L, budget.UsedBytes);
    }

    private static void ActualCapacity()
    {
        var allocator = new TrackingAllocator(extraCapacity: 7);
        var budget = new MemoryBudget(128);
        using (var image = new Image<Rgba32>(2, 2, Configuration(allocator, budget))) Equal(44L, budget.UsedBytes);
        Equal(0L, budget.UsedBytes);
        True(allocator.ClearedOnDisposal);
    }

    private static void CapacityLimitRollback()
    {
        var allocator = new TrackingAllocator(extraCapacity: 8);
        var budget = new MemoryBudget(16);
        Throws<ImageLimitExceededException>(() => _ = new Image<Gray8>(4, 4, Configuration(allocator, budget)));
        Equal(0L, budget.UsedBytes);
        Equal(1, allocator.DisposalCount);
    }

    private static void AllocatorFailureRollback()
    {
        var budget = new MemoryBudget(32);
        var configuration = new ImageConfiguration(memoryBudget: budget, memoryAllocator: new ThrowingAllocator());
        Throws<OutOfMemoryException>(() => _ = new Image<Gray8>(4, 4, configuration));
        Equal(0L, budget.UsedBytes);
    }

    private static void UndersizedAllocatorRollback()
    {
        var budget = new MemoryBudget(32);
        var allocator = new TrackingAllocator(extraCapacity: -1);
        Throws<InvalidOperationException>(() => _ = new Image<Gray8>(4, 4, Configuration(allocator, budget)));
        Equal(0L, budget.UsedBytes);
        Equal(1, allocator.DisposalCount);
        True(allocator.ClearedOnDisposal);
    }

    private static void DimensionLimit()
    {
        var allocator = new TrackingAllocator();
        var configuration = new ImageConfiguration(limits: new ImageLimits(maxWidth: 3), memoryAllocator: allocator);
        Throws<ImageLimitExceededException>(() => _ = new Image<Gray8>(4, 1, configuration));
        Equal(0, allocator.AllocationCount);
        Throws<ArgumentOutOfRangeException>(() => _ = new Image<Gray8>(4, 1, stridePixels: 3));
    }

    private static void ReservationLifecycle()
    {
        var budget = new MemoryBudget(8);
        var reservation = budget.Reserve(8);
        Equal(8L, budget.UsedBytes);
        Throws<ImageLimitExceededException>(() => budget.Reserve(1));
        reservation.Dispose();
        reservation.Dispose();
        Equal(0L, budget.UsedBytes);
        Throws<ArgumentOutOfRangeException>(() => budget.Reserve(-1));
        Throws<ArgumentOutOfRangeException>(() => new MemoryBudget(0));
    }

    private static async Task ConcurrentReservationsAsync()
    {
        var budget = new MemoryBudget(64);
        using var start = new ManualResetEventSlim();
        Task[] workers = Enumerable.Range(0, 12).Select(_ => Task.Run(() =>
        {
            start.Wait();
            for (int attempt = 0; attempt < 200; attempt++)
            {
                try
                {
                    using var reservation = budget.Reserve(16);
                    True(budget.UsedBytes >= 0 && budget.UsedBytes <= 64);
                    Thread.SpinWait(100);
                }
                catch (ImageLimitExceededException)
                {
                    //budget may be exhausted by another worker
                }
            }
        })).ToArray();
        start.Set();
        await Task.WhenAll(workers);
        Equal(0L, budget.UsedBytes);
    }

    private static void FormatMetadata()
    {
        string[] extensions = [".PNG", "png", "Png2"];
        var format = new ImageFormat(" PNG ", " IMAGE/PNG ", extensions);
        extensions[0] = "changed";
        Equal("png", format.Name);
        Equal("image/png", format.MimeType);
        SequenceEqual(new[] { "png", "png2" }, format.Extensions);
        Throws<ArgumentException>(() => _ = new ImageFormat("png", "invalid", "png"));
        Throws<ArgumentException>(() => _ = new ImageFormat("png", "image/png", "../png"));
    }

    private static void FormatDetection()
    {
        var registry = new CodecRegistry();
        var first = new StubDetector(2, new ImageFormat("first", "image/first", "first"));
        var second = new StubDetector(1, new ImageFormat("second", "image/second", "second"));
        registry.RegisterDetector(first);
        registry.RegisterDetector(second);
        Equal(2, registry.MaximumHeaderSize);
        Equal(second.Format, registry.Detect(new byte[1]));
        Equal(0, first.Calls);
        Equal(first.Format, registry.Detect(new byte[2]));
        Equal(1, second.Calls);
        Equal(null, registry.Detect(ReadOnlySpan<byte>.Empty));
        Throws<ArgumentException>(() => registry.RegisterDetector(first));
        Throws<ArgumentOutOfRangeException>(() => registry.RegisterDetector(new StubDetector(0, first.Format)));
    }

    private static void CodecRegistration()
    {
        var registry = new CodecRegistry();
        var codec = new StubCodec(new ImageFormat("custom", "image/custom", "custom"));
        registry.RegisterDecoder(codec);
        registry.RegisterEncoder(codec);
        True(registry.TryGetDecoder(" CUSTOM ", out var decoder));
        True(registry.TryGetEncoder("CUSTOM", out var encoder));
        True(ReferenceEquals(codec, decoder));
        True(ReferenceEquals(codec, encoder));
        True(!registry.TryGetDecoder("missing", out _));
        var duplicate = new StubCodec(new ImageFormat("CUSTOM", "image/custom", "other"));
        Throws<ArgumentException>(() => registry.RegisterDecoder(duplicate));
        Throws<ArgumentException>(() => registry.RegisterEncoder(duplicate));
    }

    private static void AbandonedImages()
    {
        var budget = new MemoryBudget(1024);
        AbandonImage(Configuration(new TrackingAllocator(extraCapacity: 4), budget));
        Equal(20L, budget.UsedBytes);
        CollectGarbage();
        Equal(0L, budget.UsedBytes);
    }

    private static void DisposedBufferCollection()
    {
        var allocator = new TrackingAllocator();
        var image = new Image<Gray8>(4, 4, Configuration(allocator, new MemoryBudget(1024)));
        True(allocator.LastBuffer!.IsAlive);
        image.Dispose();
        CollectGarbage();
        True(!allocator.LastBuffer.IsAlive);
        GC.KeepAlive(image);
    }

    private static void LiveImageStorage()
    {
        var allocator = new TrackingAllocator(extraCapacity: 4);
        var budget = new MemoryBudget(1024);
        using (var image = new Image<Gray8>(4, 4, Configuration(allocator, budget)))
        {
            Span<Gray8> row = image.GetPixelRowSpan(2);
            row.Fill(new Gray8(37));
            CollectGarbage();
            Equal(20L, budget.UsedBytes);
            Equal(0, allocator.DisposalCount);
            Equal(new Gray8(37), row[3]);
            row[0] = new Gray8(91);
            Equal(new Gray8(91), image[0, 2]);
            GC.KeepAlive(image);
        }

        Equal(0L, budget.UsedBytes);
        Equal(1, allocator.DisposalCount);
        True(allocator.ClearedOnDisposal);
    }

    private static void ExactLargeBuffers()
    {
        var budget = new MemoryBudget(64L * 1024 * 1024);
        var configuration = new ImageConfiguration(memoryBudget: budget);
        //just over 8 MiB, the pool would double it
        using (var image = new Image<Rgba32>(2048, 1025, configuration))
        {
            Equal(2048L * 1025 * 4, budget.UsedBytes);
            Equal(default, image[2047, 1024]);
        }

        Equal(0L, budget.UsedBytes);
        var owner = PooledPixelMemoryAllocator.Shared.Allocate<Rgba32>(2048 * 1025);
        owner.Dispose();
        owner.Dispose();
        Throws<ObjectDisposedException>(() => _ = owner.Memory);
        Throws<ArgumentOutOfRangeException>(() => PooledPixelMemoryAllocator.Shared.Allocate<Rgba32>(0));
    }

    private static void WorkingMemory()
    {
        var allocator = new TrackingAllocator(extraCapacity: 3);
        var budget = new MemoryBudget(1024);
        var memory = Configuration(allocator, budget).Allocate<int>(5);
        Equal(5, memory.Memory.Length);
        Equal(32L, budget.UsedBytes);
        True(memory.Memory.Span.IndexOfAnyExcept(0) < 0);
        memory.Memory.Span.Fill(7);
        memory.Dispose();
        memory.Dispose();
        Equal(0L, budget.UsedBytes);
        Equal(1, allocator.DisposalCount);
        True(allocator.ClearedOnDisposal);
        Throws<ObjectDisposedException>(() => _ = memory.Memory);
    }

    private static void WorkingMemoryLimit()
    {
        var allocator = new TrackingAllocator();
        var budget = new MemoryBudget(16);
        var configuration = Configuration(allocator, budget);
        using var image = new Image<Gray8>(3, 3, configuration);
        Throws<ImageLimitExceededException>(() => configuration.Allocate<byte>(8));
        Throws<ArgumentOutOfRangeException>(() => configuration.Allocate<byte>(0));
        Equal(9L, budget.UsedBytes);
        Equal(1, allocator.AllocationCount);
    }

    private static void LiveWorkingMemoryStorage()
    {
        var allocator = new TrackingAllocator(extraCapacity: 3);
        var budget = new MemoryBudget(1024);
        using (IMemoryOwner<int> owner = Configuration(allocator, budget).Allocate<int>(5))
        {
            Memory<int> memory = owner.Memory;
            Span<int> span = memory.Span;
            span.Fill(37);
            CollectGarbage();
            Equal(32L, budget.UsedBytes);
            Equal(0, allocator.DisposalCount);
            Equal(37, span[4]);
            memory.Span[0] = 91;
            Equal(91, owner.Memory.Span[0]);
            GC.KeepAlive(owner);
        }

        Equal(0L, budget.UsedBytes);
        Equal(1, allocator.DisposalCount);
        True(allocator.ClearedOnDisposal);
    }

    private static void PixelConversions()
    {
        var color = new Rgba32(10, 20, 30, 40);
        Equal(new Bgra32(30, 20, 10, 40), ConvertPixel<Rgba32, Bgra32>(color));
        Equal(color, ConvertPixel<Bgra32, Rgba32>(new Bgra32(30, 20, 10, 40)));
        Equal(color, ConvertPixel<Rgba32, Rgba32>(color));
        Equal(new Rgb24(10, 20, 30), ConvertPixel<Rgba32, Rgb24>(color));
        Equal(new Rgba32(10, 20, 30, 255), ConvertPixel<Rgb24, Rgba32>(new Rgb24(10, 20, 30)));
        Equal(new Bgra32(30, 20, 10, 255), ConvertPixel<Rgb24, Bgra32>(new Rgb24(10, 20, 30)));
        Equal(new Rgba32(7, 7, 7, 255), ConvertPixel<Gray8, Rgba32>(new Gray8(7)));
        Equal(new Bgra32(128, 128, 128, 255), ConvertPixel<Gray16, Bgra32>(new Gray16(128 * 257)));
    }

    private static void NeutralGrayscale()
    {
        for (int i = 0; i <= byte.MaxValue; i++)
        {
            byte value = (byte)i;
            var color = new Rgba32(value, value, value);
            Equal(new Gray8(value), Gray8.FromRgba32(color));
            Equal(new Gray16((ushort)(value * 257)), Gray16.FromRgba32(color));
            Equal(color, new Gray8(value).ToRgba32());
        }

        for (int i = 0; i <= ushort.MaxValue; i++)
        {
            var gray = new Gray16((ushort)i);
            var expected = new Gray8((byte)Math.Round(i / 257.0));
            Equal(expected, Gray8.FromRgba32(gray.ToRgba32()));
            Equal(expected, ConvertPixel<Gray16, Gray8>(gray));
        }
    }

    private static void Gray16RowNarrowing()
    {
        var source = new Gray16[ushort.MaxValue + 1];
        var gray8 = new Gray8[source.Length];
        var rgb24 = new Rgb24[source.Length];
        var rgba32 = new Rgba32[source.Length];
        var bgra32 = new Bgra32[source.Length];
        for (int value = 0; value < source.Length; value++)
            source[value] = new Gray16((ushort)value);

        PixelConverter.Convert<Gray16, Gray8>(source, gray8);
        PixelConverter.Convert<Gray16, Rgb24>(source, rgb24);
        PixelConverter.Convert<Gray16, Rgba32>(source, rgba32);
        PixelConverter.Convert<Gray16, Bgra32>(source, bgra32);

        for (int value = 0; value < source.Length; value++)
        {
            Vector4 normalized = source[value].ToVector4();
            Equal(Gray8.FromVector4(normalized), gray8[value]);
            Equal(Rgb24.FromVector4(normalized), rgb24[value]);
            Equal(Rgba32.FromVector4(normalized), rgba32[value]);
            Equal(Bgra32.FromVector4(normalized), bgra32[value]);
            Equal(byte.MaxValue, rgba32[value].A);
            Equal(byte.MaxValue, bgra32[value].A);
        }
    }

    private static void GrayscaleWeights()
    {
        (Rgba32 Color, byte Luma)[] samples = [(new(255, 0, 0), 54), (new(0, 255, 0), 182), (new(0, 0, 255), 18)];

        foreach (var (color, luma) in samples)
        {
            Equal(new Gray8(luma), Gray8.FromRgba32(color));
            Equal(new Gray8(luma), Gray8.FromVector4(color.ToVector4()));
        }

        //alpha is ignored
        Equal(new Gray8(54), Gray8.FromRgba32(new Rgba32(255, 0, 0, 0)));
    }

    private static void VectorConversions()
    {
        for (int i = 0; i <= byte.MaxValue; i++)
        {
            byte value = (byte)i;
            var color = new Rgba32(value, (byte)(255 - value), 0, value);
            Equal(color, Rgba32.FromVector4(color.ToVector4()));
            Equal(Bgra32.FromRgba32(color), Bgra32.FromVector4(color.ToVector4()));
            Equal(Rgb24.FromRgba32(color), Rgb24.FromVector4(color.ToVector4()));
            Equal(new Gray8(value), Gray8.FromVector4(new Gray8(value).ToVector4()));
        }

        for (int i = 0; i <= ushort.MaxValue; i++)
        {
            var gray = new Gray16((ushort)i);
            Equal(gray, Gray16.FromVector4(gray.ToVector4()));
        }

        Equal(new Vector4(1, 0, 0, 1), new Rgb24(255, 0, 0).ToVector4());
        Equal(new Rgba32(0, 255, 0, 255), Rgba32.FromVector4(new Vector4(-1, 2, float.NaN, float.PositiveInfinity)));
        Equal(new Gray16(ushort.MaxValue), Gray16.FromVector4(new Vector4(9)));
    }

    private static void GrayscaleAlpha()
    {
        Vector3[] colors = [new(0.25f, 0.5f, 0.75f), new(1, 0, 0), new(0, 1, 0), new(0, 0, 1), Vector3.Zero, Vector3.One];
        float[] alphaValues = [float.NaN, float.NegativeInfinity, -1, 0, 0.5f, 1, 2, float.PositiveInfinity];
        foreach (Vector3 color in colors)
        {
            var opaque = new Vector4(color, 1);
            foreach (float alpha in alphaValues)
            {
                var input = new Vector4(color, alpha);
                Equal(Gray8.FromVector4(opaque), Gray8.FromVector4(input));
                Equal(Gray16.FromVector4(opaque), Gray16.FromVector4(input));
            }
        }

        Rgba32[] packedColors = [new(64, 128, 192), new(255, 0, 0), new(0, 255, 0), new(0, 0, 255), new(0, 0, 0), new(255, 255, 255)];
        foreach (Rgba32 color in packedColors)
        {
            for (int alpha = 0; alpha <= byte.MaxValue; alpha++)
            {
                var input = new Rgba32(color.R, color.G, color.B, (byte)alpha);
                Equal(Gray8.FromRgba32(color), Gray8.FromRgba32(input));
                Equal(Gray16.FromRgba32(color), Gray16.FromRgba32(input));
            }
        }
    }

    private static void GrayscaleConversionPaths()
    {
        (Rgba32 Color, byte Luma8, ushort Luma16)[] regressions = [(new(0, 5, 179), 16, 4240), (new(0, 0, 62), 4, 1150)];
        foreach (var (pixel, luma8, luma16) in regressions)
        {
            Equal(new Gray8(luma8), Gray8.FromRgba32(pixel));
            Equal(new Gray8(luma8), Gray8.FromVector4(pixel.ToVector4()));
            Equal(new Gray16(luma16), Gray16.FromRgba32(pixel));
            Equal(new Gray16(luma16), Gray16.FromVector4(pixel.ToVector4()));
        }

        byte[] channels = [0, 1, 2, 5, 16, 31, 62, 63, 64, 127, 128, 129, 178, 179, 191, 254, 255];
        foreach (byte red in channels)
        {
            foreach (byte green in channels)
            {
                foreach (byte blue in channels)
                {
                    var pixel = new Rgba32(red, green, blue, (byte)(red ^ green ^ blue));
                    Equal(Gray8.FromRgba32(pixel), Gray8.FromVector4(pixel.ToVector4()));
                    Equal(Gray16.FromRgba32(pixel), Gray16.FromVector4(pixel.ToVector4()));
                }
            }
        }
    }

    private static void GrayscaleRounding()
    {
        Equal(new Gray8(128), Gray8.FromVector4(new Vector4(0.5f)));
        Equal(new Gray16(32768), Gray16.FromVector4(new Vector4(0.5f)));

        for (int value = 0; value < byte.MaxValue; value++)
        {
            float midpoint = (value + 0.5f) / byte.MaxValue;
            Equal(new Gray8((byte)value), Gray8.FromVector4(new Vector4(MathF.BitDecrement(midpoint))));
            Equal(new Gray8((byte)(value + 1)), Gray8.FromVector4(new Vector4(MathF.BitIncrement(midpoint))));
        }

        for (int value = 0; value < ushort.MaxValue; value++)
        {
            float midpoint = (value + 0.5f) / ushort.MaxValue;
            Equal(new Gray16((ushort)value), Gray16.FromVector4(new Vector4(MathF.BitDecrement(midpoint))));
            Equal(new Gray16((ushort)(value + 1)), Gray16.FromVector4(new Vector4(MathF.BitIncrement(midpoint))));
        }
    }

    private static void NormalizedVectorChannels()
    {
        (float Input, float Normalized)[] channels =
            [(float.NaN, 0), (float.NegativeInfinity, 0), (-float.MaxValue, 0), (-float.Epsilon, 0),
            (0, 0), (0.25f, 0.25f), (0.75f, 0.75f), (1, 1), (MathF.BitIncrement(1), 1),
            (float.MaxValue, 1), (float.PositiveInfinity, 1)];

        foreach (var red in channels)
        {
            foreach (var green in channels)
            {
                foreach (var blue in channels)
                {
                    var input = new Vector4(red.Input, green.Input, blue.Input, float.NaN);
                    var normalized = new Vector4(red.Normalized, green.Normalized, blue.Normalized, 0);
                    Equal(Gray8.FromVector4(normalized), Gray8.FromVector4(input));
                    Equal(Gray16.FromVector4(normalized), Gray16.FromVector4(input));
                    foreach (var alpha in channels)
                    {
                        input.W = alpha.Input;
                        normalized.W = alpha.Normalized;
                        Equal(Rgba32.FromVector4(normalized), Rgba32.FromVector4(input));
                        Equal(Rgb24.FromVector4(normalized), Rgb24.FromVector4(input));
                        Equal(Bgra32.FromVector4(normalized), Bgra32.FromVector4(input));
                    }
                }
            }
        }
    }

    private static void RowConversion()
    {
        Rgb24[] source = [new(1, 2, 3), new(4, 5, 6)];
        Bgra32 sentinel = new(9, 9, 9, 9);
        Bgra32[] destination = [sentinel, sentinel, sentinel];
        PixelConverter.Convert<Rgb24, Bgra32>(source, destination);
        SequenceEqual([new(3, 2, 1), new(6, 5, 4), sentinel], destination);
        PixelConverter.Convert<Bgra32, Bgra32>(new Bgra32[] { new(1, 1, 1) }, destination);
        SequenceEqual([new(1, 1, 1), new(6, 5, 4), sentinel], destination);
        Throws<ArgumentException>(() => PixelConverter.Convert<Rgb24, Bgra32>(source, new Bgra32[1]));
        Throws<ArgumentException>(() => PixelConverter.Convert<Rgb24, Rgb24>(source, new Rgb24[1]));
        PixelConverter.Convert<Rgb24, Bgra32>([], []);
    }

    private static TDestination ConvertPixel<TSource, TDestination>(TSource pixel)
        where TSource : unmanaged, IPixel<TSource>
        where TDestination : unmanaged, IPixel<TDestination>
    {
        TDestination[] result = new TDestination[1];
        PixelConverter.Convert<TSource, TDestination>([pixel], result);
        return result[0];
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void AbandonImage(ImageConfiguration configuration)
    {
        _ = new Image<Gray8>(4, 4, configuration);
    }

    private static void CollectGarbage()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    private static Image<Rgba32> NumberedRaster()
    {
        var image = new Image<Rgba32>(4, 3, stridePixels: 6);
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++) image[x, y] = new Rgba32((byte)(y * image.Width + x), 0, 0);
        }

        return image;
    }

    private static ImageConfiguration Configuration(IPixelMemoryAllocator allocator, MemoryBudget budget)
    {
        return new(memoryAllocator: allocator, memoryBudget: budget);
    }

    private static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"Expected {expected}; received {actual}.");
    }

    private static void SequenceEqual<T>(IEnumerable<T> expected, IEnumerable<T> actual)
    {
        if (!expected.SequenceEqual(actual))
            throw new InvalidOperationException("Sequences differ.");
    }

    private static void True(bool condition)
    {
        if (!condition)
            throw new InvalidOperationException("Expected condition to be true.");
    }

    private static void Throws<TException>(Action action)
        where TException : Exception
    {
        try { action(); }
        catch (TException) { return; }

        throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
    }

    private static async Task ThrowsAsync<TException>(Func<ValueTask> action)
        where TException : Exception
    {
        try { await action(); }
        catch (TException) { return; }

        throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
    }

    private sealed class ThrowingAllocator : IPixelMemoryAllocator
    {
        public IMemoryOwner<TPixel> Allocate<TPixel>(int minimumLength)
            where TPixel : unmanaged
        {
            throw new OutOfMemoryException("Simulated allocation failure.");
        }
    }

    private readonly struct InvalidStoragePixel : IPixel<InvalidStoragePixel>
    {
        public static PixelFormat Format { get => Rgba32.Format; }

        public static InvalidStoragePixel FromRgba32(Rgba32 pixel)
        {
            return default;
        }

        public static InvalidStoragePixel FromVector4(Vector4 pixel)
        {
            return default;
        }

        public Rgba32 ToRgba32()
        {
            return default;
        }

        public Vector4 ToVector4()
        {
            return default;
        }
    }

    private sealed class StubDetector : IImageFormatDetector
    {
        public int HeaderSize { get; }

        public ImageFormat Format { get; }

        public int Calls { get; private set; }

        public StubDetector(int headerSize, ImageFormat format)
        {
            HeaderSize = headerSize;
            Format = format;
        }

        public ImageFormat? Detect(ReadOnlySpan<byte> header)
        {
            Calls++;
            return Format;
        }
    }

    private sealed class StubCodec : IImageDecoder, IImageEncoder
    {
        public ImageFormat Format { get; }

        public ImageCodecCapabilities Capabilities { get => ImageCodecCapabilities.None; }

        public StubCodec(ImageFormat format)
        {
            Format = format;
        }

        public ValueTask<ImageDescriptor> IdentifyAsync(Stream input, DecoderOptions options, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public ValueTask<Image<TPixel>> DecodeAsync<TPixel>(Stream input, DecoderOptions options, CancellationToken cancellationToken = default)
            where TPixel : unmanaged, IPixel<TPixel>
        {
            throw new NotSupportedException();
        }

        public ValueTask EncodeAsync<TPixel>(IPixelSource<TPixel> source, Stream output, EncoderOptions options, CancellationToken cancellationToken = default)
            where TPixel : unmanaged, IPixel<TPixel>
        {
            throw new NotSupportedException();
        }
    }

    private sealed class TrackingAllocator : IPixelMemoryAllocator
    {
        private readonly int _extraCapacity;

        public int AllocationCount { get; private set; }

        public int DisposalCount { get; private set; }

        public bool ClearedOnDisposal { get; private set; } = true;

        public WeakReference? LastBuffer { get; private set; }

        public TrackingAllocator(int extraCapacity = 0)
        {
            _extraCapacity = extraCapacity;
        }

        public IMemoryOwner<TPixel> Allocate<TPixel>(int minimumLength)
            where TPixel : unmanaged
        {
            AllocationCount++;
            return new Owner<TPixel>(checked(minimumLength + _extraCapacity), this);
        }

        private sealed class Owner<TPixel> : IMemoryOwner<TPixel> where TPixel : unmanaged
        {
            private TPixel[]? _pixels;
            private readonly TrackingAllocator _allocator;

            public Memory<TPixel> Memory { get => _pixels ?? throw new ObjectDisposedException(nameof(Owner<TPixel>)); }

            public Owner(int length, TrackingAllocator allocator)
            {
                _pixels = new TPixel[length];
                MemoryMarshal.AsBytes(_pixels.AsSpan()).Fill(0xAC);
                _allocator = allocator;
                _allocator.LastBuffer = new WeakReference(_pixels);
            }

            public void Dispose()
            {
                if (_pixels is null)
                    return;
                _allocator.DisposalCount++;
                _allocator.ClearedOnDisposal &= MemoryMarshal.AsBytes(_pixels.AsSpan()).IndexOfAnyExcept((byte)0) < 0;
                _pixels = null;
            }
        }
    }
}
