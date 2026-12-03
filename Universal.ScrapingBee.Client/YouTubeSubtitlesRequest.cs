using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for YouTube video subtitles, returned as provider JSON.</summary>
    public class YouTubeSubtitlesRequest
    {
        /// <summary>The YouTube video identifier.</summary>
        [JsonProperty("video_id")]
        public string VideoId { get; set; } = string.Empty;

        /// <summary>Subtitle language code. An unavailable language returns HTTP 404.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }

        /// <summary>Subtitle source: auto_generated or uploader_provided.</summary>
        [JsonProperty("subtitle_origin")]
        public string? SubtitleOrigin { get; set; }

        /// <summary>Caller-defined request tag.</summary>
        [JsonProperty("tag")]
        public string? Tag { get; set; }

        /// <summary>Additional provider query parameters.</summary>
        [JsonExtensionData]
        public IDictionary<string, JToken> AdditionalParameters { get; set; } = new Dictionary<string, JToken>();
    }
}
