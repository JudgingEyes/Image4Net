namespace JudgingEyes.Image4Net.Codecs
{
    /// <summary>
    /// Codec capabilities.
    /// </summary>
    [Flags]
    public enum ImageCodecCapabilities
    {
        None = 0,
        //no raster allocation
        Identify = 1,
        Decode = 2,
        Encode = 4,
        //frames or pages; format-specific semantics
        MultipleFrames = 8,
        //without the full raster
        RegionDecode = 16,
        //incremental
        SequentialDecode = 32,
    }
}
