using System.Net;

namespace Services
{
    public class ApiException : Exception
    {
        public HttpStatusCode? StatusCode { get; }

        public ApiException(string message, HttpStatusCode? statusCode = null, Exception? inner = null)
            : base(message, inner)
        {
            StatusCode = statusCode;
        }

        public bool IsUnauthorized => StatusCode == HttpStatusCode.Unauthorized;
    }
}
