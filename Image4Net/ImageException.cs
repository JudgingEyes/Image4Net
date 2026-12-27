namespace JudgingEyes.Image4Net
{
    /// <summary>
    /// Base exception
    /// </summary>
    public class ImageException : Exception
    {
        public ImageException(string message, Exception? innerException = null) 
            : base(message, innerException)
        {
        }
    }
}
