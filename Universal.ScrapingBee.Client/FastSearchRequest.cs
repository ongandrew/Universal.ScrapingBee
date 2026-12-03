using Newtonsoft.Json;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for the Fast Search API.</summary>
    public class FastSearchRequest
    {
        /// <summary>The search query.</summary>
        [JsonProperty("search")]
        public string Search { get; set; } = string.Empty;

        /// <summary>ISO country code used to localize results.</summary>
        [JsonProperty("country_code")]
        public string? CountryCode { get; set; }

        /// <summary>One-based result page.</summary>
        [JsonProperty("page")]
        public int? Page { get; set; }

        /// <summary>Caller-defined request tag.</summary>
        [JsonProperty("tag")]
        public string? Tag { get; set; }
    }
}
