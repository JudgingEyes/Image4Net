namespace JudgingEyes.Image4Net.Color
{
    /// <summary>
    /// Alpha interpretation.
    /// </summary>
    public enum AlphaMode
    {
        None,
        //color independent of alpha
        Straight,
        //color multiplied by alpha
        Premultiplied
    }
}
