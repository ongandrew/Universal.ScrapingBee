using System.Collections.Generic;
using System.Net.Http;
using Newtonsoft.Json;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for the ScrapingBee HTML API. Null options use the service defaults.</summary>
    public class ScrapeRequest : ScrapeOptions
    {
        /// <summary>The absolute HTTP or HTTPS URL to scrape.</summary>
        [JsonProperty("url")]
        public string Url { get; set; } = string.Empty;

        /// <summary>The target request method: GET, POST, or PUT.</summary>
        [JsonIgnore]
        public HttpMethod Method { get; set; } = HttpMethod.Get;

        /// <summary>Optional target request body. The caller retains ownership.</summary>
        [JsonIgnore]
        public HttpContent? Content { get; set; }

        /// <summary>Target headers without the Spb- prefix. Forwarding is enabled automatically when supplied.</summary>
        [JsonIgnore]
        public IDictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
    }
}
