using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    public partial class ScrapingBeeClient
    {
        /// <summary>Gets YouTube search results.</summary>
        public Task<JObject> SearchYouTubeAsync(YouTubeSearchRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            ValidateRequired(request.Search, nameof(request.Search));
            return GetJsonAsync<JObject>("youtube/search", SerializeParameters(request), cancellationToken);
        }

        /// <summary>Gets YouTube video metadata.</summary>
        public Task<JObject> GetYouTubeMetadataAsync(YouTubeMetadataRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            ValidateRequired(request.VideoId, nameof(request.VideoId));
            return GetJsonAsync<JObject>("youtube/metadata", SerializeParameters(request), cancellationToken);
        }

        /// <summary>Gets subtitle JSON grouped by origin and language. An unavailable language returns HTTP 404.</summary>
        public Task<JObject> GetYouTubeSubtitlesAsync(YouTubeSubtitlesRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            ValidateRequired(request.VideoId, nameof(request.VideoId));
            return GetJsonAsync<JObject>("youtube/subtitles", SerializeParameters(request), cancellationToken);
        }
    }
}
