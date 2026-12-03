using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for scraping a ChatGPT response.</summary>
    public class ChatGptRequest
    {
        /// <summary>The prompt to submit to ChatGPT.</summary>
        [JsonProperty("prompt")]
        public string Prompt { get; set; } = string.Empty;

        /// <summary>Enable web-enhanced responses.</summary>
        [JsonProperty("search")]
        public bool? Search { get; set; }

        /// <summary>Include the full source HTML.</summary>
        [JsonProperty("add_html")]
        public bool? AddHtml { get; set; }

        /// <summary>ISO country code for request geolocation.</summary>
        [JsonProperty("country_code")]
        public string? CountryCode { get; set; }

        /// <summary>Caller-defined request tag.</summary>
        [JsonProperty("tag")]
        public string? Tag { get; set; }

        /// <summary>Additional provider query parameters.</summary>
        [JsonExtensionData]
        public IDictionary<string, JToken> AdditionalParameters { get; set; } = new Dictionary<string, JToken>();
    }
}
