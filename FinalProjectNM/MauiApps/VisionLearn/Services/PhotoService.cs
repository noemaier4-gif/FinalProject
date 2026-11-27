namespace Services
{
    public class PhotoService
    {
        public bool CanTakePhoto => MediaPicker.Default.IsCaptureSupported;

        public async Task<string?> TakePhotoAsync()
        {
            if (!CanTakePhoto)
            {
                return null;
            }

            var status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                throw new PermissionException("אין הרשאה למצלמה");
            }

            var photo = await MediaPicker.Default.CapturePhotoAsync();
            return await SaveLocallyAsync(photo);
        }

        public async Task<string?> PickPhotoAsync()
        {
            var photo = await MediaPicker.Default.PickPhotoAsync();
            return await SaveLocallyAsync(photo);
        }

        private static async Task<string?> SaveLocallyAsync(FileResult? photo)
        {
            if (photo is null)
            {
                return null;
            }

            string extension = Path.GetExtension(photo.FileName);
            if (string.IsNullOrEmpty(extension))
            {
                extension = ".jpg";
            }

            string localPath = Path.Combine(FileSystem.CacheDirectory, $"photo_{DateTime.Now:yyyyMMdd_HHmmss}{extension}");

            await using var source = await photo.OpenReadAsync();
            await using var target = File.Create(localPath);
            await source.CopyToAsync(target);

            return localPath;
        }
    }
}
