namespace YMH219_ImageClassifier
{
    public class BatchClassifier
    {
        private readonly IImageClassifier classifier;

        public BatchClassifier(IImageClassifier classifier)
        {
            this.classifier = classifier;
        }

        public List<BatchItem> ClassifyFolder(string folderPath, IProgress<(int Done, int Total)>? progress = null)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Klasör bulunamadı: {folderPath}");
            }

            string[] files = Directory
                .GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
                .Where(ImageFiles.IsSupported)
                .OrderBy(path => path)
                .ToArray();

            var items = new List<BatchItem>();
            foreach (string file in files)
            {
                try
                {
                    items.Add(new BatchItem(file, classifier.Classify(file), null));
                }
                catch (Exception ex) when (ex is InvalidImageException or FileNotFoundException)
                {
                    items.Add(new BatchItem(file, null, ex.Message));
                }

                progress?.Report((items.Count, files.Length));
            }

            return items;
        }
    }
}
