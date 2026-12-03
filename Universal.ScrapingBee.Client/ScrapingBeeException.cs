using System.Collections.Generic;
using Universal.Common.Net.Http;

namespace Universal.ScrapingBee.Client
{
    /// <summary>A non-success API response, retaining its status, body, and response headers.</summary>
    public class ScrapingBeeException : HttpException
    {
        /// <summary>Response and content headers, matched case-insensitively.</summary>
        public IReadOnlyDictionary<string, string[]> Headers { get; }

        /// <summary>Creates an exception from a failed API response.</summary>
        public ScrapingBeeException(int statusCode, string reason, string content, IReadOnlyDictionary<string, string[]> headers)
            : base(statusCode, reason, content)
        {
            Headers = headers;
        }
    }
}
