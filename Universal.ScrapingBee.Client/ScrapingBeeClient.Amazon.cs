using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    public partial class ScrapingBeeClient
    {
        /// <summary>Gets Amazon product details.</summary>
        public Task<JObject> GetAmazonProductAsync(AmazonProductRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            ValidateRequired(request.Query, nameof(request.Query));
            return GetJsonAsync<JObject>("amazon/product", SerializeParameters(request), cancellationToken);
        }

        /// <summary>Gets Amazon search results.</summary>
        public Task<JObject> SearchAmazonAsync(AmazonSearchRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            ValidateRequired(request.Query, nameof(request.Query));
            ValidatePage(request.StartPage, nameof(request.StartPage));
            ValidatePage(request.Pages, nameof(request.Pages));
            return GetJsonAsync<JObject>("amazon/search", SerializeParameters(request), cancellationToken);
        }

        /// <summary>Gets Amazon pricing and offers.</summary>
        public Task<JObject> GetAmazonPricingAsync(AmazonPricingRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            ValidateRequired(request.Asin, nameof(request.Asin));
            return GetJsonAsync<JObject>("amazon/pricing", SerializeParameters(request), cancellationToken);
        }
    }
}
