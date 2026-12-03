using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    public partial class ScrapingBeeClient
    {
        /// <summary>Gets a scraped Gemini response, retaining text, citations, and other provider fields.</summary>
        public Task<JObject> QueryGeminiAsync(GeminiRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            ValidateRequired(request.Prompt, nameof(request.Prompt));
            return GetJsonAsync<JObject>("gemini", SerializeParameters(request), cancellationToken);
        }
    }
}
