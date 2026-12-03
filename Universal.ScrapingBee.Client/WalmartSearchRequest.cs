using Newtonsoft.Json;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for Walmart search results.</summary>
    public class WalmartSearchRequest : WalmartRequest
    {
        /// <summary>The Walmart search query.</summary>
        [JsonProperty("query")]
        public string Query { get; set; } = string.Empty;

        /// <summary>One-based first result page.</summary>
        [JsonProperty("start_page")]
        public int? StartPage { get; set; }

        /// <summary>Minimum price.</summary>
        [JsonProperty("min_price")]
        public int? MinPrice { get; set; }

        /// <summary>Maximum price.</summary>
        [JsonProperty("max_price")]
        public int? MaxPrice { get; set; }

        /// <summary>Sort order: best_match, price_low, price_high, or best_seller.</summary>
        [JsonProperty("sort_by")]
        public string? SortBy { get; set; }

        /// <summary>Delivery speed: today, tomorrow, 2_days, or anytime.</summary>
        [JsonProperty("fulfillment_speed")]
        public string? FulfillmentSpeed { get; set; }

        /// <summary>Use in_store to filter for store fulfillment.</summary>
        [JsonProperty("fulfillment_type")]
        public string? FulfillmentType { get; set; }
    }
}
