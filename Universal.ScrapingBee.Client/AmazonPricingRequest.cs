using Newtonsoft.Json;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for Amazon product pricing and offers.</summary>
    public class AmazonPricingRequest : AmazonRequest
    {
        /// <summary>The product ASIN.</summary>
        [JsonProperty("asin")]
        public string Asin { get; set; } = string.Empty;
    }
}
