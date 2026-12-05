namespace YMH219_ImageClassifier
{
    public record BatchItem(string FilePath, ClassificationResult? Result, string? Error)
    {
        public bool Succeeded => Result != null;
    }
}
