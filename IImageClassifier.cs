namespace YMH219_ImageClassifier
{
    public interface IImageClassifier : IDisposable
    {
        IReadOnlyList<string> Labels { get; }

        ClassificationResult Classify(string imagePath);
    }
}
