using System.Collections.Generic;
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for the ScrapingBee HTML API. Null options use the service defaults.</summary>
    public class ScrapeRequest
    {
        /// <summary>The absolute HTTP or HTTPS URL to scrape.</summary>
        [JsonProperty("url")]
        public string Url { get; set; } = string.Empty;

        /// <summary>The target request method: GET, POST, or PUT.</summary>
        [JsonIgnore]
        public HttpMethod Method { get; set; } = HttpMethod.Get;

        /// <summary>Optional target request body. The caller retains ownership.</summary>
        [JsonIgnore]
        public HttpContent? Content { get; set; }

        /// <summary>Target headers without the Spb- prefix. Forwarding is enabled automatically when supplied.</summary>
        [JsonIgnore]
        public IDictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();

        /// <summary>Execute JavaScript in a hosted browser.</summary>
        [JsonProperty("render_js")]
        public bool? RenderJs { get; set; }

        /// <summary>Return page content as Markdown.</summary>
        [JsonProperty("return_page_markdown")]
        public bool? ReturnPageMarkdown { get; set; }

        /// <summary>Return page content as text.</summary>
        [JsonProperty("return_page_text")]
        public bool? ReturnPageText { get; set; }

        /// <summary>Return the original source before JavaScript execution.</summary>
        [JsonProperty("return_page_source")]
        public bool? ReturnPageSource { get; set; }

        /// <summary>Wrap the result in the service's JSON envelope.</summary>
        [JsonProperty("json_response")]
        public bool? JsonResponse { get; set; }

        /// <summary>Include HTML alongside a transformed response.</summary>
        [JsonProperty("add_html")]
        public bool? AddHtml { get; set; }

        /// <summary>CSS or XPath extraction rules, including nested and list rules.</summary>
        [JsonProperty("extract_rules")]
        public JObject? ExtractRules { get; set; }

        /// <summary>AI extraction instructions keyed by output field.</summary>
        [JsonProperty("ai_extract_rules")]
        public JObject? AiExtractRules { get; set; }

        /// <summary>A natural-language extraction query.</summary>
        [JsonProperty("ai_query")]
        public string? AiQuery { get; set; }

        /// <summary>A CSS selector limiting AI extraction to part of the page.</summary>
        [JsonProperty("ai_selector")]
        public string? AiSelector { get; set; }

        /// <summary>A JavaScript scenario containing service-defined instructions.</summary>
        [JsonProperty("js_scenario")]
        public JObject? JsScenario { get; set; }

        /// <summary>Return a PNG screenshot. Requires JavaScript rendering.</summary>
        [JsonProperty("screenshot")]
        public bool? Screenshot { get; set; }

        /// <summary>Capture the full page. Requires JavaScript rendering.</summary>
        [JsonProperty("screenshot_full_page")]
        public bool? ScreenshotFullPage { get; set; }

        /// <summary>Capture the element matching this CSS selector.</summary>
        [JsonProperty("screenshot_selector")]
        public string? ScreenshotSelector { get; set; }

        /// <summary>Block image and CSS resources.</summary>
        [JsonProperty("block_resources")]
        public bool? BlockResources { get; set; }

        /// <summary>Block advertisements.</summary>
        [JsonProperty("block_ads")]
        public bool? BlockAds { get; set; }

        /// <summary>Use the premium proxy pool.</summary>
        [JsonProperty("premium_proxy")]
        public bool? PremiumProxy { get; set; }

        /// <summary>Use the stealth proxy pool.</summary>
        [JsonProperty("stealth_proxy")]
        public bool? StealthProxy { get; set; }

        /// <summary>Proxy country code.</summary>
        [JsonProperty("country_code")]
        public string? CountryCode { get; set; }

        /// <summary>A caller-provided proxy URL.</summary>
        [JsonProperty("own_proxy")]
        public string? OwnProxy { get; set; }

        /// <summary>Proxy session identifier for reusing an IP address.</summary>
        [JsonProperty("session_id")]
        public int? SessionId { get; set; }

        /// <summary>Cookies in the service's documented cookie string format.</summary>
        [JsonProperty("cookies")]
        public string? Cookies { get; set; }

        /// <summary>Forward target headers alongside service-generated headers.</summary>
        [JsonProperty("forward_headers")]
        public bool? ForwardHeaders { get; set; }

        /// <summary>Forward only the supplied target headers.</summary>
        [JsonProperty("forward_headers_pure")]
        public bool? ForwardHeadersPure { get; set; }

        /// <summary>Additional wait after loading, in milliseconds.</summary>
        [JsonProperty("wait")]
        public int? Wait { get; set; }

        /// <summary>A CSS selector to wait for before returning.</summary>
        [JsonProperty("wait_for")]
        public string? WaitFor { get; set; }

        /// <summary>Browser loading event to await, such as domcontentloaded or networkidle0.</summary>
        [JsonProperty("wait_browser")]
        public string? WaitBrowser { get; set; }

        /// <summary>Service request timeout in milliseconds.</summary>
        [JsonProperty("timeout")]
        public int? Timeout { get; set; }

        /// <summary>Return the target HTTP status code through the API response.</summary>
        [JsonProperty("transparent_status_code")]
        public bool? TransparentStatusCode { get; set; }

        /// <summary>Emulated device, such as desktop or mobile.</summary>
        [JsonProperty("device")]
        public string? Device { get; set; }

        /// <summary>Browser viewport width in pixels.</summary>
        [JsonProperty("window_width")]
        public int? WindowWidth { get; set; }

        /// <summary>Browser viewport height in pixels.</summary>
        [JsonProperty("window_height")]
        public int? WindowHeight { get; set; }

        /// <summary>Use auto to let the service choose a successful scraping configuration.</summary>
        [JsonProperty("mode")]
        public string? Mode { get; set; }

        /// <summary>Maximum credit cost permitted in auto mode.</summary>
        [JsonProperty("max_cost")]
        public int? MaxCost { get; set; }

        /// <summary>Name of a saved scraping configuration.</summary>
        [JsonProperty("scraping_config")]
        public string? ScrapingConfig { get; set; }

        /// <summary>Caller-defined request tag.</summary>
        [JsonProperty("tag")]
        public string? Tag { get; set; }

        /// <summary>Additional service query parameters, including newly introduced options.</summary>
        [JsonExtensionData]
        public IDictionary<string, JToken> AdditionalParameters { get; set; } = new Dictionary<string, JToken>();
    }
}
