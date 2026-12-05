namespace YMH219_ImageClassifier
{
    public record LabelScore(string Label, float Probability);

    public record ClassificationResult(string PredictedLabel, float Confidence, IReadOnlyList<LabelScore> Scores);
}
