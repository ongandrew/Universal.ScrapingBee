using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Common options for the Amazon APIs. Null options use the service defaults.</summary>
    public class AmazonRequest
    {
        /// <summary>Use the faster mode without JavaScript rendering.</summary>
        [JsonProperty("light_request")]
        public bool? LightRequest { get; set; }

        /// <summary>Emulated device. Pricing supports desktop only.</summary>
        [JsonProperty("device")]
        public string? Device { get; set; }

        /// <summary>Amazon domain suffix, such as com, co.uk, or com.au.</summary>
        [JsonProperty("domain")]
        public string? Domain { get; set; }

        /// <summary>Request origin country. Use ZipCode when it matches the domain country.</summary>
        [JsonProperty("country")]
        public string? Country { get; set; }

        /// <summary>Delivery postal code.</summary>
        [JsonProperty("zip_code")]
        public string? ZipCode { get; set; }

        /// <summary>Display language code.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }

        /// <summary>ISO currency code.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>Include the source HTML.</summary>
        [JsonProperty("add_html")]
        public bool? AddHtml { get; set; }

        /// <summary>Caller-defined request tag.</summary>
        [JsonProperty("tag")]
        public string? Tag { get; set; }

        /// <summary>Additional provider query parameters.</summary>
        [JsonExtensionData]
        public IDictionary<string, JToken> AdditionalParameters { get; set; } = new Dictionary<string, JToken>();
    }
}
