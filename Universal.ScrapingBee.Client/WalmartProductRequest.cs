using Newtonsoft.Json;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for Walmart product details.</summary>
    public class WalmartProductRequest : WalmartRequest
    {
        /// <summary>The Walmart product identifier.</summary>
        [JsonProperty("product_id")]
        public string ProductId { get; set; } = string.Empty;
    }
}
