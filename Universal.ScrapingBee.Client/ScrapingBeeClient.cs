using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Universal.Common.Net.Http;

namespace Universal.ScrapingBee.Client
{
    /// <summary>A single-attempt client for the ScrapingBee APIs.</summary>
    public partial class ScrapingBeeClient : HttpServiceClient
    {
        /// <summary>The default API base URI.</summary>
        public static Uri DefaultBaseUri { get; } = new Uri("https://app.scrapingbee.com/api/v1/");

        private static JObject SerializeParameters(object request)
        {
            JsonSerializer serializer = JsonSerializer.Create(new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            return JObject.FromObject(request, serializer);
        }

        private static string SerializeQuery(JObject parameters)
        {
            List<string> query = new List<string>();
            foreach (JProperty parameter in parameters.Properties())
            {
                if (parameter.Name == "api_key")
                {
                    throw new ArgumentException("Configure authentication through the client API key.", nameof(parameters));
                }
                if (parameter.Value.Type != JTokenType.Null)
                {
                    string value = parameter.Value.Type == JTokenType.String
                        ? parameter.Value.Value<string>()!
                        : parameter.Value.ToString(Formatting.None);
                    query.Add(Uri.EscapeDataString(parameter.Name) + "=" + Uri.EscapeDataString(value));
                }
            }
            return string.Join("&", query);
        }

        private static T Deserialize<T>(string content)
        {
            T? result = JsonConvert.DeserializeObject<T>(content, new JsonSerializerSettings { DateParseHandling = DateParseHandling.None });
            if (result is null)
            {
                throw new JsonSerializationException("The API returned a null JSON result.");
            }
            return result;
        }

        private static void ValidateSearch(string search, int? page)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                throw new ArgumentException("A search query is required.", nameof(search));
            }
            if (page < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "Page numbers start at one.");
            }
        }

        private static void ValidateRequired(string? value, string field)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"{field} is required.", "request");
            }
        }

        private static void ValidatePage(int? page, string name)
        {
            if (page < 1)
            {
                throw new ArgumentOutOfRangeException(name, "Page numbers and counts must be positive.");
            }
        }

        private readonly string _apiKey;
        private readonly HttpClient _transport;
        private readonly bool _ownsHttpClient;
        private bool _disposed;

        /// <summary>The API base URI used by this client.</summary>
        public Uri BaseUri { get; }

        /// <summary>Creates a client that owns its HTTP transport, with a three-minute transport timeout.</summary>
        public ScrapingBeeClient(string apiKey) : this(apiKey, DefaultBaseUri, null, true)
        {
        }

        /// <summary>Creates a client borrowing the supplied HTTP transport without changing its settings.</summary>
        public ScrapingBeeClient(string apiKey, HttpClient httpClient)
            : this(apiKey, DefaultBaseUri, httpClient ?? throw new ArgumentNullException(nameof(httpClient)), false)
        {
        }

        /// <summary>Creates a client for a custom API endpoint, borrowing the supplied HTTP transport.</summary>
        public ScrapingBeeClient(string apiKey, Uri baseUri, HttpClient httpClient)
            : this(apiKey, baseUri, httpClient ?? throw new ArgumentNullException(nameof(httpClient)), false)
        {
        }

        private ScrapingBeeClient(string apiKey, Uri baseUri, HttpClient? httpClient, bool ownsHttpClient)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentException("An API key is required.", nameof(apiKey));
            }
            if (baseUri is null)
            {
                throw new ArgumentNullException(nameof(baseUri));
            }
            if (!baseUri.IsAbsoluteUri || (baseUri.Scheme != "https" && baseUri.Scheme != "http")
                || !string.IsNullOrEmpty(baseUri.Query) || !string.IsNullOrEmpty(baseUri.Fragment))
            {
                throw new ArgumentException("An absolute HTTP or HTTPS base URI without a query or fragment is required.", nameof(baseUri));
            }

            _apiKey = apiKey;
            _transport = httpClient ?? new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
            _ownsHttpClient = ownsHttpClient;
            BaseUri = new Uri(baseUri.AbsoluteUri.TrimEnd('/') + "/");
        }

        /// <summary>Scrapes a page. The caller owns the response; request content remains caller-owned.</summary>
        /// <exception cref="ScrapingBeeException">The API returned a non-success status, including a target error when transparent status codes are enabled.</exception>
        public async Task<HttpResponseMessage> ScrapeAsync(ScrapeRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            if (!Uri.TryCreate(request.Url, UriKind.Absolute, out Uri? targetUri)
                || (targetUri.Scheme != "http" && targetUri.Scheme != "https"))
            {
                throw new ArgumentException("An absolute HTTP or HTTPS target URL is required.", nameof(request));
            }
            if (request.Method != HttpMethod.Get && request.Method != HttpMethod.Post && request.Method != HttpMethod.Put)
            {
                throw new ArgumentException("The HTML API supports GET, POST, and PUT requests.", nameof(request));
            }

            JObject parameters = SerializeParameters(request);
            if (request.Headers.Count > 0 && request.ForwardHeadersPure != true && request.ForwardHeaders is null)
            {
                parameters["forward_headers"] = true;
            }

            using (HttpRequestMessage httpRequestMessage = new HttpRequestMessage(request.Method, BuildUri(string.Empty, parameters)))
            {
                foreach (KeyValuePair<string, string> header in request.Headers)
                {
                    httpRequestMessage.Headers.Add("Spb-" + header.Key, header.Value);
                }
                httpRequestMessage.Content = request.Content is null ? null : new BorrowedContent(request.Content);
                return await SendAsync(httpRequestMessage, cancellationToken).ConfigureAwait(false);
            }
        }

        /// <summary>Scrapes a text response and disposes the underlying HTTP response.</summary>
        public async Task<string> ScrapeTextAsync(ScrapeRequest request, CancellationToken cancellationToken = default)
        {
            using (HttpResponseMessage response = await ScrapeAsync(request, cancellationToken).ConfigureAwait(false))
            {
                return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
        }

        /// <summary>Deserializes extraction output or a JSON envelope into the caller's chosen type.</summary>
        public async Task<T> ScrapeJsonAsync<T>(ScrapeRequest request, CancellationToken cancellationToken = default)
        {
            string content = await ScrapeTextAsync(request, cancellationToken).ConfigureAwait(false);
            return Deserialize<T>(content);
        }

        /// <summary>Searches Google and returns the provider JSON, whose shape depends on the search type.</summary>
        public Task<JObject> SearchGoogleAsync(GoogleSearchRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            ValidateSearch(request.Search, request.Page);
            return GetJsonAsync<JObject>("google", SerializeParameters(request), cancellationToken);
        }

        /// <summary>Searches using the Fast Search API and returns the provider JSON.</summary>
        public Task<JObject> FastSearchAsync(FastSearchRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            ValidateSearch(request.Search, request.Page);
            return GetJsonAsync<JObject>("fast_search", SerializeParameters(request), cancellationToken);
        }

        /// <summary>Gets real-time account usage. The service permits six calls per minute.</summary>
        public Task<Usage> GetUsageAsync(CancellationToken cancellationToken = default)
        {
            return GetJsonAsync<Usage>("usage", new JObject(), cancellationToken);
        }

        /// <inheritdoc />
        protected sealed override HttpClient CreateHttpClient()
        {
            return _transport;
        }

        /// <inheritdoc />
        protected override Task PreProcessHttpRequestMessageAsync(HttpRequestMessage httpRequestMessage, CancellationToken cancellationToken)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ScrapingBeeClient));
            }
            cancellationToken.ThrowIfCancellationRequested();
            httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        protected override async Task HandleNonSuccessStatusCodeAsync(HttpResponseMessage httpResponseMessage, CancellationToken cancellationToken)
        {
            using (httpResponseMessage)
            {
                string content = await httpResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(false);
                Dictionary<string, string[]> headers = httpResponseMessage.Headers.Concat(httpResponseMessage.Content.Headers)
                    .GroupBy(header => header.Key, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(group => group.Key, group => group.SelectMany(header => header.Value).ToArray(), StringComparer.OrdinalIgnoreCase);
                throw new ScrapingBeeException((int)httpResponseMessage.StatusCode, httpResponseMessage.ReasonPhrase ?? string.Empty, content, headers);
            }
        }

        /// <inheritdoc />
        protected override void Dispose(bool disposing)
        {
            if (!_disposed && disposing && _ownsHttpClient)
            {
                _transport.Dispose();
            }
            _disposed = true;
            base.Dispose(false);
        }

        private async Task<T> GetJsonAsync<T>(string path, JObject parameters, CancellationToken cancellationToken)
        {
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, BuildUri(path, parameters)))
            using (HttpResponseMessage response = await SendAsync(request, cancellationToken).ConfigureAwait(false))
            {
                string content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return Deserialize<T>(content);
            }
        }

        private Uri BuildUri(string path, JObject parameters)
        {
            System.UriBuilder uriBuilder = new System.UriBuilder(new Uri(BaseUri, path))
            {
                Query = SerializeQuery(parameters)
            };
            return uriBuilder.Uri;
        }

        private class BorrowedContent : HttpContent
        {
            private readonly HttpContent _content;

            public BorrowedContent(HttpContent content)
            {
                _content = content;
                foreach (KeyValuePair<string, IEnumerable<string>> header in content.Headers)
                {
                    Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
            {
                return _content.CopyToAsync(stream);
            }

            protected override bool TryComputeLength(out long length)
            {
                length = _content.Headers.ContentLength ?? 0;
                return _content.Headers.ContentLength.HasValue;
            }
        }
    }
}
