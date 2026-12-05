using System.Globalization;
using System.Text;

namespace YMH219_ImageClassifier
{
    public static class CsvResultWriter
    {
        private const char Separator = ';';

        public static void Save(string csvPath, IReadOnlyList<BatchItem> items, IReadOnlyList<string> labels)
        {
            var lines = new List<string>();

            var header = new List<string> { "Dosya", "Tahmin", "Güven" };
            header.AddRange(labels);
            header.Add("Hata");
            lines.Add(JoinRow(header));

            foreach (BatchItem item in items)
            {
                var row = new List<string>
                {
                    item.FilePath,
                    item.Result?.PredictedLabel ?? string.Empty,
                    FormatProbability(item.Result?.Confidence)
                };

                foreach (string label in labels)
                {
                    LabelScore? score = item.Result?.Scores.FirstOrDefault(s => s.Label == label);
                    row.Add(FormatProbability(score?.Probability));
                }

                row.Add(item.Error ?? string.Empty);
                lines.Add(JoinRow(row));
            }

            File.WriteAllLines(csvPath, lines, new UTF8Encoding(true));
        }

        private static string FormatProbability(float? value)
        {
            return value.HasValue ? value.Value.ToString("F4", CultureInfo.CurrentCulture) : string.Empty;
        }

        private static string JoinRow(IEnumerable<string> values)
        {
            return string.Join(Separator, values.Select(Escape));
        }

        private static string Escape(string value)
        {
            if (value.Contains(Separator) || value.Contains('"') || value.Contains('\n'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }

            return value;
        }
    }
}
