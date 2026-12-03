using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Parameters for YouTube search results.</summary>
    public class YouTubeSearchRequest
    {
        /// <summary>The YouTube search query.</summary>
        [JsonProperty("search")]
        public string Search { get; set; } = string.Empty;

        /// <summary>Upload date filter: last_hour, today, this_week, this_month, or this_year.</summary>
        [JsonProperty("upload_date")]
        public string? UploadDate { get; set; }

        /// <summary>Result type: video, channel, playlist, or movie.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>Duration filter: &lt;4, 4-20, or &gt;20.</summary>
        [JsonProperty("duration")]
        public string? Duration { get; set; }

        /// <summary>Sort order: relevance, upload_date, view_count, or rating.</summary>
        [JsonProperty("sort_by")]
        public string? SortBy { get; set; }

        /// <summary>Require high-definition videos.</summary>
        [JsonProperty("hd")]
        public bool? Hd { get; set; }

        /// <summary>Require 4K videos.</summary>
        [JsonProperty("4k")]
        public bool? FourK { get; set; }

        /// <summary>Require videos with subtitles.</summary>
        [JsonProperty("subtitles")]
        public bool? Subtitles { get; set; }

        /// <summary>Require a Creative Commons license.</summary>
        [JsonProperty("creative_commons")]
        public bool? CreativeCommons { get; set; }

        /// <summary>Require live content.</summary>
        [JsonProperty("live")]
        public bool? Live { get; set; }

        /// <summary>Require 360-degree video.</summary>
        [JsonProperty("360")]
        public bool? ThreeSixty { get; set; }

        /// <summary>Require 3D video.</summary>
        [JsonProperty("3d")]
        public bool? ThreeD { get; set; }

        /// <summary>Require HDR video.</summary>
        [JsonProperty("hdr")]
        public bool? Hdr { get; set; }

        /// <summary>Require videos with location information.</summary>
        [JsonProperty("location")]
        public bool? Location { get; set; }

        /// <summary>Require VR180 video.</summary>
        [JsonProperty("vr180")]
        public bool? Vr180 { get; set; }

        /// <summary>Caller-defined request tag.</summary>
        [JsonProperty("tag")]
        public string? Tag { get; set; }

        /// <summary>Additional provider query parameters.</summary>
        [JsonExtensionData]
        public IDictionary<string, JToken> AdditionalParameters { get; set; } = new Dictionary<string, JToken>();
    }
}
