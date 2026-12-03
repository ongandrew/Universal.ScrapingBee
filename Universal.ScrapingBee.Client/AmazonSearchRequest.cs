using Newtonsoft.Json;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for Amazon search results.</summary>
    public class AmazonSearchRequest : AmazonRequest
    {
        /// <summary>The Amazon search query.</summary>
        [JsonProperty("query")]
        public string Query { get; set; } = string.Empty;

        /// <summary>One-based first result page.</summary>
        [JsonProperty("start_page")]
        public int? StartPage { get; set; }

        /// <summary>Number of pages to retrieve.</summary>
        [JsonProperty("pages")]
        public int? Pages { get; set; }

        /// <summary>Sort order: most_recent, price_low_to_high, price_high_to_low, featured, average_review, or bestsellers.</summary>
        [JsonProperty("sort_by")]
        public string? SortBy { get; set; }

        /// <summary>Amazon category identifier.</summary>
        [JsonProperty("category_id")]
        public string? CategoryId { get; set; }

        /// <summary>Filter results by merchant identifier.</summary>
        [JsonProperty("merchant_id")]
        public string? MerchantId { get; set; }

        /// <summary>Select matching product variants automatically.</summary>
        [JsonProperty("autoselect_variant")]
        public bool? AutoselectVariant { get; set; }

        /// <summary>Include a base64 screenshot; the service ignores light_request when enabled.</summary>
        [JsonProperty("screenshot")]
        public bool? Screenshot { get; set; }
    }
}
