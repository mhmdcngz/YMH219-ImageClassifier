using System.Diagnostics;
using FlowerTrainer;
using Microsoft.ML;
using Microsoft.ML.Vision;

string dataFolder = args.Length > 0 ? args[0] : Path.Combine("Data", "Train");
string modelPath = args.Length > 1 ? args[1] : Path.Combine("Models", "FlowerModel.zip");

if (!Directory.Exists(dataFolder))
{
    Console.Error.WriteLine($"Veri klasörü bulunamadı: {Path.GetFullPath(dataFolder)}");
    return 1;
}

List<ImageData> images = ImageData.LoadFromFolder(dataFolder);
int classCount = images.Select(i => i.Label).Distinct().Count();

if (classCount < 2)
{
    Console.Error.WriteLine("Eğitim için en az 2 sınıf klasörü gerekli.");
    return 1;
}

Console.WriteLine($"{images.Count} görüntü, {classCount} sınıf bulundu.");

var mlContext = new MLContext(seed: 219);
IDataView allData = mlContext.Data.ShuffleRows(mlContext.Data.LoadFromEnumerable(images), seed: 219);
var split = mlContext.Data.TrainTestSplit(allData, testFraction: 0.2, seed: 219);

var trainerOptions = new ImageClassificationTrainer.Options
{
    FeatureColumnName = "Image",
    LabelColumnName = "LabelKey",
    Arch = ImageClassificationTrainer.Architecture.ResnetV250,
    WorkspacePath = Path.Combine(Path.GetTempPath(), "FlowerTrainer"),
    MetricsCallback = metrics => Console.WriteLine(metrics)
};

var pipeline = mlContext.Transforms.Conversion.MapValueToKey("LabelKey", nameof(ImageData.Label))
    .Append(mlContext.Transforms.LoadRawImageBytes("Image", null, nameof(ImageData.ImagePath)))
    .Append(mlContext.MulticlassClassification.Trainers.ImageClassification(trainerOptions))
    .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

var stopwatch = Stopwatch.StartNew();
ITransformer model = pipeline.Fit(split.TrainSet);
stopwatch.Stop();

IDataView predictions = model.Transform(split.TestSet);
var evaluation = mlContext.MulticlassClassification.Evaluate(predictions, labelColumnName: "LabelKey");

Console.WriteLine();
Console.WriteLine($"Eğitim süresi: {stopwatch.Elapsed:mm\\:ss}");
Console.WriteLine($"Doğruluk (micro): {evaluation.MicroAccuracy:P1}");
Console.WriteLine($"Doğruluk (macro): {evaluation.MacroAccuracy:P1}");
Console.WriteLine(evaluation.ConfusionMatrix.GetFormattedConfusionTable());

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(modelPath))!);
mlContext.Model.Save(model, allData.Schema, modelPath);
Console.WriteLine($"Model kaydedildi: {Path.GetFullPath(modelPath)}");

return 0;
