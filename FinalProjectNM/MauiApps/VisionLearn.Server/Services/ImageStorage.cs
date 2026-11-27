namespace VisionLearn.Server.Services;

public interface IImageStorage
{
    Task<string> SaveAsync(Stream image, string extension);
    string GetFullPath(string fileName);
    void Delete(string fileName);
}

public class ImageStorage : IImageStorage
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private readonly string _folder;

    public ImageStorage(IWebHostEnvironment env, IConfiguration config)
    {
        string folderName = config["Storage:UploadsFolder"] ?? "Uploads";
        _folder = Path.Combine(env.ContentRootPath, folderName);
        Directory.CreateDirectory(_folder);
    }

    public async Task<string> SaveAsync(Stream image, string extension)
    {
        extension = extension.ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            extension = ".jpg";
        }

        string fileName = $"{Guid.NewGuid():N}{extension}";
        await using var file = File.Create(Path.Combine(_folder, fileName));
        await image.CopyToAsync(file);
        return fileName;
    }

    public string GetFullPath(string fileName) => Path.Combine(_folder, Path.GetFileName(fileName));

    public void Delete(string fileName)
    {
        string path = GetFullPath(fileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
