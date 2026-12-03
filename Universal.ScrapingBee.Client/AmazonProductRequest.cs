using Newtonsoft.Json;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for Amazon product details.</summary>
    public class AmazonProductRequest : AmazonRequest
    {
        /// <summary>The product ASIN.</summary>
        [JsonProperty("query")]
        public string Query { get; set; } = string.Empty;

        /// <summary>Include a base64 screenshot; the service ignores light_request when enabled.</summary>
        [JsonProperty("screenshot")]
        public bool? Screenshot { get; set; }
    }
}
