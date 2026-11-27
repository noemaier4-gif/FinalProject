using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Models;

namespace Services
{
    public class ApiClient
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly HttpClient _http;
        private readonly SessionService _session;

        public ApiClient(HttpClient http, SessionService session)
        {
            _http = http;
            _session = session;
        }

        public Task<T> GetAsync<T>(string url) =>
            SendAsync<T>(() => new HttpRequestMessage(HttpMethod.Get, url));

        public Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest body) =>
            SendAsync<TResponse>(() => new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(body, options: JsonOptions)
            });

        public Task<TResponse> PutAsync<TRequest, TResponse>(string url, TRequest body) =>
            SendAsync<TResponse>(() => new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = JsonContent.Create(body, options: JsonOptions)
            });

        public async Task DeleteAsync(string url)
        {
            using var response = await SendRawAsync(new HttpRequestMessage(HttpMethod.Delete, url));
        }

        public Task<T> UploadImageAsync<T>(string url, string filePath)
        {
            return SendAsync<T>(() =>
            {
                var content = new MultipartFormDataContent();
                var fileContent = new StreamContent(File.OpenRead(filePath));
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(GetImageContentType(filePath));
                content.Add(fileContent, "image", Path.GetFileName(filePath));
                return new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
            });
        }

        public async Task<byte[]> GetBytesAsync(string url)
        {
            using var response = await SendRawAsync(new HttpRequestMessage(HttpMethod.Get, url));
            return await response.Content.ReadAsByteArrayAsync();
        }

        private async Task<T> SendAsync<T>(Func<HttpRequestMessage> createRequest)
        {
            using var response = await SendRawAsync(createRequest());

            var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
            if (result is null)
            {
                throw new ApiException("השרת החזיר תשובה ריקה", response.StatusCode);
            }
            return result;
        }

        private async Task<HttpResponseMessage> SendRawAsync(HttpRequestMessage request)
        {
            if (_session.Current is not null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.Current.Token);
            }

            HttpResponseMessage response;
            try
            {
                response = await _http.SendAsync(request);
            }
            catch (HttpRequestException ex)
            {
                throw new ApiException("אין חיבור לשרת. לבדוק שהשרת רץ ושיש אינטרנט", null, ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new ApiException("השרת לא ענה בזמן, נסו שוב", null, ex);
            }
            finally
            {
                request.Dispose();
            }

            if (response.IsSuccessStatusCode)
            {
                return response;
            }

            string message = await ReadErrorMessageAsync(response);
            var statusCode = response.StatusCode;
            response.Dispose();

            if (statusCode == HttpStatusCode.Unauthorized && _session.Current is not null)
            {
                _session.Clear();
            }

            throw new ApiException(message, statusCode);
        }

        private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
        {
            try
            {
                var error = await response.Content.ReadFromJsonAsync<ApiError>(JsonOptions);
                if (!string.IsNullOrWhiteSpace(error?.Message))
                {
                    return error.Message;
                }
            }
            catch (JsonException)
            {
            }

            return response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "צריך להתחבר מחדש",
                HttpStatusCode.NotFound => "הפריט לא נמצא",
                HttpStatusCode.BadRequest => "הנתונים שנשלחו לא תקינים",
                _ => $"שגיאה בשרת ({(int)response.StatusCode})"
            };
        }

        private static string GetImageContentType(string path) =>
            Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => "image/jpeg"
            };
    }
}
