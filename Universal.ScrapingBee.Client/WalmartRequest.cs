using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Common options for the Walmart APIs. Null options use the service defaults.</summary>
    public class WalmartRequest
    {
        /// <summary>Walmart domain suffix, such as com.</summary>
        [JsonProperty("domain")]
        public string? Domain { get; set; }

        /// <summary>Emulated device.</summary>
        [JsonProperty("device")]
        public string? Device { get; set; }

        /// <summary>Delivery postal code.</summary>
        [JsonProperty("delivery_zip")]
        public string? DeliveryZip { get; set; }

        /// <summary>Walmart store identifier.</summary>
        [JsonProperty("store_id")]
        public string? StoreId { get; set; }

        /// <summary>Use the faster mode without JavaScript rendering.</summary>
        [JsonProperty("light_request")]
        public bool? LightRequest { get; set; }

        /// <summary>Include a base64 screenshot; the service ignores light_request when enabled.</summary>
        [JsonProperty("screenshot")]
        public bool? Screenshot { get; set; }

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
