using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for the Google Search API. Null options use the service defaults.</summary>
    public class GoogleSearchRequest
    {
        /// <summary>The Google search query.</summary>
        [JsonProperty("search")]
        public string Search { get; set; } = string.Empty;

        /// <summary>Search type: classic, news, maps, images, lens, shopping, ai_mode, or ads.</summary>
        [JsonProperty("search_type")]
        public string? SearchType { get; set; }

        /// <summary>Country from which the search originates.</summary>
        [JsonProperty("country_code")]
        public string? CountryCode { get; set; }

        /// <summary>One-based result page.</summary>
        [JsonProperty("page")]
        public int? Page { get; set; }

        /// <summary>Number of result pages to aggregate.</summary>
        [JsonProperty("pages")]
        public int? Pages { get; set; }

        /// <summary>Recency filter, such as past_day or past_year.</summary>
        [JsonProperty("date_range")]
        public string? DateRange { get; set; }

        /// <summary>Emulated device.</summary>
        [JsonProperty("device")]
        public string? Device { get; set; }

        /// <summary>Include the source HTML.</summary>
        [JsonProperty("add_html")]
        public bool? AddHtml { get; set; }

        /// <summary>Use the service's cheaper light request mode.</summary>
        [JsonProperty("light_request")]
        public bool? LightRequest { get; set; }

        /// <summary>Expand collapsed AI Overviews.</summary>
        [JsonProperty("expand_aio")]
        public bool? ExpandAio { get; set; }

        /// <summary>Extra Google URL parameters, passed as a query string.</summary>
        [JsonProperty("extra_params")]
        public string? ExtraParams { get; set; }

        /// <summary>Exclude results from spelling-corrected queries.</summary>
        [JsonProperty("nfpr")]
        public bool? Nfpr { get; set; }

        /// <summary>Search latitude in decimal degrees.</summary>
        [JsonProperty("latitude")]
        public double? Latitude { get; set; }

        /// <summary>Search longitude in decimal degrees.</summary>
        [JsonProperty("longitude")]
        public double? Longitude { get; set; }

        /// <summary>Search radius in meters.</summary>
        [JsonProperty("radius")]
        public int? Radius { get; set; }

        /// <summary>Minimum Shopping price in the marketplace's currency.</summary>
        [JsonProperty("min_price")]
        public decimal? MinPrice { get; set; }

        /// <summary>Maximum Shopping price in the marketplace's currency.</summary>
        [JsonProperty("max_price")]
        public decimal? MaxPrice { get; set; }

        /// <summary>Shopping result sort order.</summary>
        [JsonProperty("sort_by")]
        public string? SortBy { get; set; }

        /// <summary>Caller-defined request tag.</summary>
        [JsonProperty("tag")]
        public string? Tag { get; set; }

        /// <summary>Additional provider query parameters.</summary>
        [JsonExtensionData]
        public IDictionary<string, JToken> AdditionalParameters { get; set; } = new Dictionary<string, JToken>();
    }
}
