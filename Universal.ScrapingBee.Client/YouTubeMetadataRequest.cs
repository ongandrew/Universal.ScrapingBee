using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for YouTube video metadata.</summary>
    public class YouTubeMetadataRequest
    {
        /// <summary>The YouTube video identifier.</summary>
        [JsonProperty("video_id")]
        public string VideoId { get; set; } = string.Empty;

        /// <summary>Caller-defined request tag.</summary>
        [JsonProperty("tag")]
        public string? Tag { get; set; }

        /// <summary>Additional provider query parameters.</summary>
        [JsonExtensionData]
        public IDictionary<string, JToken> AdditionalParameters { get; set; } = new Dictionary<string, JToken>();
    }
}
