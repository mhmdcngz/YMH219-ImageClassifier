namespace YMH219_ImageClassifier
{
    public class InvalidImageException : Exception
    {
        public InvalidImageException(string message) : base(message)
        {
        }

        public InvalidImageException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
