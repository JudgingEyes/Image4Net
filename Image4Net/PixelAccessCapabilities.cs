namespace JudgingEyes.Image4Net
{
    /// <summary>
    /// Supported pixel access patterns.
    /// </summary>
    [Flags]
    public enum PixelAccessCapabilities
    {
        None = 0,
        //ascending rows
        SequentialRows = 1,
        //any row order
        RandomRows = 2,
        //rectangles, any order
        Regions = 4
    }
}
