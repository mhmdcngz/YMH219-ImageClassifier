namespace YMH219_ImageClassifier
{
    public static class ImageFiles
    {
        public static readonly string[] SupportedExtensions = [".jpg", ".jpeg", ".png", ".bmp"];

        public static bool IsSupported(string path)
        {
            return SupportedExtensions.Contains(Path.GetExtension(path).ToLowerInvariant());
        }
    }
}
