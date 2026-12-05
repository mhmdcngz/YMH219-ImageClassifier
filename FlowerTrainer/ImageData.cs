namespace FlowerTrainer;

public class ImageData
{
    private static readonly string[] SupportedExtensions = [".jpg", ".jpeg", ".png", ".bmp"];

    public string ImagePath { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;

    public static List<ImageData> LoadFromFolder(string rootFolder)
    {
        var images = new List<ImageData>();

        foreach (string classFolder in Directory.GetDirectories(rootFolder))
        {
            string label = Path.GetFileName(classFolder);

            foreach (string file in Directory.GetFiles(classFolder))
            {
                string extension = Path.GetExtension(file).ToLowerInvariant();
                if (SupportedExtensions.Contains(extension))
                {
                    images.Add(new ImageData { ImagePath = Path.GetFullPath(file), Label = label });
                }
            }
        }

        return images;
    }
}
