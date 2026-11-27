using Models;

namespace Services
{
    public class ScanService
    {
        private readonly ApiClient _api;
        private readonly string _cacheFolder;

        public ScanService(ApiClient api)
        {
            _api = api;
            _cacheFolder = Path.Combine(FileSystem.CacheDirectory, "scans");
            Directory.CreateDirectory(_cacheFolder);
        }

        public async Task<ScanDetails> ClassifyAsync(string localImagePath)
        {
            var scan = await _api.UploadImageAsync<ScanDetails>("api/scans", localImagePath);
            File.Copy(localImagePath, GetCachePath(scan.Id), overwrite: true);
            return scan;
        }

        public Task<List<ScanSummary>> GetScansAsync(string? search = null)
        {
            string url = string.IsNullOrWhiteSpace(search)
                ? "api/scans"
                : $"api/scans?search={Uri.EscapeDataString(search.Trim())}";
            return _api.GetAsync<List<ScanSummary>>(url);
        }

        public Task<ScanDetails> GetScanAsync(int id) =>
            _api.GetAsync<ScanDetails>($"api/scans/{id}");

        public Task<ScanDetails> SendFeedbackAsync(int id, bool isCorrect, string? correctedLabel) =>
            _api.PutAsync<FeedbackRequest, ScanDetails>(
                $"api/scans/{id}/feedback", new FeedbackRequest(isCorrect, correctedLabel));

        public async Task DeleteAsync(int id)
        {
            await _api.DeleteAsync($"api/scans/{id}");
            string path = GetCachePath(id);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        public Task<UserStats> GetStatsAsync() => _api.GetAsync<UserStats>("api/stats/me");

        public async Task<string?> GetImagePathAsync(int id)
        {
            string path = GetCachePath(id);
            if (File.Exists(path))
            {
                return path;
            }

            try
            {
                byte[] bytes = await _api.GetBytesAsync($"api/scans/{id}/image");
                await File.WriteAllBytesAsync(path, bytes);
                return path;
            }
            catch (ApiException)
            {
                return null;
            }
        }

        public void ClearCache()
        {
            foreach (string file in Directory.GetFiles(_cacheFolder))
            {
                File.Delete(file);
            }
        }

        private string GetCachePath(int id) => Path.Combine(_cacheFolder, $"{id}.jpg");
    }
}
