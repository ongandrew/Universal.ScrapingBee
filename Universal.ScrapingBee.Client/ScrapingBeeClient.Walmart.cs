using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    public partial class ScrapingBeeClient
    {
        /// <summary>Gets Walmart search results.</summary>
        public Task<JObject> SearchWalmartAsync(WalmartSearchRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            ValidateRequired(request.Query, nameof(request.Query));
            ValidatePage(request.StartPage, nameof(request.StartPage));
            return GetJsonAsync<JObject>("walmart/search", SerializeParameters(request), cancellationToken);
        }

        /// <summary>Gets Walmart product details.</summary>
        public Task<JObject> GetWalmartProductAsync(WalmartProductRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            ValidateRequired(request.ProductId, nameof(request.ProductId));
            return GetJsonAsync<JObject>("walmart/product", SerializeParameters(request), cancellationToken);
        }
    }
}
