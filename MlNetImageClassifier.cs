using Microsoft.ML;
using Microsoft.ML.Data;

namespace YMH219_ImageClassifier
{
    public sealed class MlNetImageClassifier : IImageClassifier
    {
        private static readonly string[] SupportedExtensions = [".jpg", ".jpeg", ".png", ".bmp"];

        private readonly MLContext mlContext = new MLContext();
        private readonly PredictionEngine<ModelInput, ModelOutput> predictionEngine;

        public IReadOnlyList<string> Labels { get; }

        public MlNetImageClassifier(string modelPath)
        {
            if (!File.Exists(modelPath))
            {
                throw new FileNotFoundException("Model dosyası bulunamadı.", modelPath);
            }

            ITransformer model;
            try
            {
                model = mlContext.Model.Load(modelPath, out _);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("Model dosyası okunamadı veya bozuk.", ex);
            }

            predictionEngine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);
            Labels = ReadLabels(predictionEngine.OutputSchema);
        }

        public ClassificationResult Classify(string imagePath)
        {
            if (!File.Exists(imagePath))
            {
                throw new FileNotFoundException("Görüntü dosyası bulunamadı.", imagePath);
            }

            string extension = Path.GetExtension(imagePath).ToLowerInvariant();
            if (!SupportedExtensions.Contains(extension))
            {
                throw new InvalidImageException($"Desteklenmeyen dosya türü: {extension}");
            }

            EnsureReadableImage(imagePath);

            ModelOutput output;
            try
            {
                output = predictionEngine.Predict(new ModelInput { ImagePath = imagePath });
            }
            catch (Exception ex)
            {
                throw new InvalidImageException("Görüntü işlenemedi. Dosya bozuk ya da geçerli bir resim değil.", ex);
            }

            List<LabelScore> scores = Labels
                .Zip(output.Score, (label, score) => new LabelScore(label, score))
                .OrderByDescending(s => s.Probability)
                .ToList();

            return new ClassificationResult(output.PredictedLabel, scores[0].Probability, scores);
        }

        public void Dispose()
        {
            predictionEngine.Dispose();
        }

        private static void EnsureReadableImage(string imagePath)
        {
            try
            {
                using FileStream stream = File.OpenRead(imagePath);
                using Image image = Image.FromStream(stream, false, false);
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
            {
                throw new InvalidImageException("Dosya geçerli bir resim değil veya okunamıyor.", ex);
            }
        }

        private static IReadOnlyList<string> ReadLabels(DataViewSchema schema)
        {
            VBuffer<ReadOnlyMemory<char>> keyValues = default;
            schema["LabelKey"].GetKeyValues(ref keyValues);
            return keyValues.DenseValues().Select(value => value.ToString()).ToList();
        }
    }
}
