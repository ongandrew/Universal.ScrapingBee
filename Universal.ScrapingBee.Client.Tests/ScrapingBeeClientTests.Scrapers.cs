using System;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    public partial class ScrapingBeeClientTests
    {
        [TestMethod]
        [DataRow("amazon/product", "query")]
        [DataRow("amazon/search", "query")]
        [DataRow("amazon/pricing", "asin")]
        [DataRow("walmart/search", "query")]
        [DataRow("walmart/product", "product_id")]
        [DataRow("chatgpt", "prompt")]
        [DataRow("gemini", "prompt")]
        [DataRow("youtube/search", "search")]
        [DataRow("youtube/metadata", "video_id")]
        [DataRow("youtube/subtitles", "video_id")]
        public async Task SpecializedApis_RequiredParameters_UseDocumentedRoutesAndWireNames(string path, string parameter)
        {
            using RecordingHandler handler = new RecordingHandler((request, token) =>
            {
                Assert.AreEqual(HttpMethod.Get, request.Method);
                Assert.AreEqual("/api/v1/" + path, request.RequestUri!.AbsolutePath);
                NameValueCollection query = new Universal.Common.UriBuilder(request.RequestUri).QueryParameters;
                Assert.AreEqual("test + & 世界", query[parameter]);
                Assert.AreEqual(1, query.Count);
                Assert.AreEqual("Bearer", request.Headers.Authorization!.Scheme);
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"provider_field\":{\"value\":42}}")
                });
            });
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);
            JObject result = path switch
            {
                "amazon/product" => await client.GetAmazonProductAsync(new AmazonProductRequest { Query = "test + & 世界" }),
                "amazon/search" => await client.SearchAmazonAsync(new AmazonSearchRequest { Query = "test + & 世界" }),
                "amazon/pricing" => await client.GetAmazonPricingAsync(new AmazonPricingRequest { Asin = "test + & 世界" }),
                "walmart/search" => await client.SearchWalmartAsync(new WalmartSearchRequest { Query = "test + & 世界" }),
                "walmart/product" => await client.GetWalmartProductAsync(new WalmartProductRequest { ProductId = "test + & 世界" }),
                "chatgpt" => await client.QueryChatGptAsync(new ChatGptRequest { Prompt = "test + & 世界" }),
                "gemini" => await client.QueryGeminiAsync(new GeminiRequest { Prompt = "test + & 世界" }),
                "youtube/search" => await client.SearchYouTubeAsync(new YouTubeSearchRequest { Search = "test + & 世界" }),
                "youtube/metadata" => await client.GetYouTubeMetadataAsync(new YouTubeMetadataRequest { VideoId = "test + & 世界" }),
                _ => await client.GetYouTubeSubtitlesAsync(new YouTubeSubtitlesRequest { VideoId = "test + & 世界" })
            };

            Assert.AreEqual(42, result["provider_field"]!["value"]!.Value<int>());
            Assert.AreEqual(1, handler.Calls);
        }

        [TestMethod]
        public async Task SearchYouTubeAsync_NumericWireNamesAndComparisonFilter_PreservesParameters()
        {
            using RecordingHandler handler = new RecordingHandler((request, token) =>
            {
                NameValueCollection query = new Universal.Common.UriBuilder(request.RequestUri!).QueryParameters;
                Assert.AreEqual("true", query["4k"]);
                Assert.AreEqual("true", query["360"]);
                Assert.AreEqual("false", query["3d"]);
                Assert.AreEqual("<4", query["duration"]);
                Assert.AreEqual("true", query["creative_commons"]);
                Assert.AreEqual("this_week", query["upload_date"]);
                Assert.IsNull(query["FourK"]);
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") });
            });
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);
            await client.SearchYouTubeAsync(new YouTubeSearchRequest
            {
                Search = "test",
                FourK = true,
                ThreeSixty = true,
                ThreeD = false,
                Duration = "<4",
                CreativeCommons = true,
                UploadDate = "this_week"
            });
        }

        [TestMethod]
        public async Task SearchAmazonAsync_SharedAndSearchOptions_SerializesProviderValues()
        {
            using RecordingHandler handler = new RecordingHandler((request, token) =>
            {
                NameValueCollection query = new Universal.Common.UriBuilder(request.RequestUri!).QueryParameters;
                Assert.AreEqual("com.au", query["domain"]);
                Assert.AreEqual("2000", query["zip_code"]);
                Assert.AreEqual("AUD", query["currency"]);
                Assert.AreEqual("mobile", query["device"]);
                Assert.AreEqual("3", query["start_page"]);
                Assert.AreEqual("2", query["pages"]);
                Assert.AreEqual("merchant-123", query["merchant_id"]);
                Assert.AreEqual("true", query["autoselect_variant"]);
                Assert.AreEqual("false", query["light_request"]);
                Assert.AreEqual("price_low_to_high", query["sort_by"]);
                Assert.AreEqual("future", query["new_option"]);
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") });
            });
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);
            await client.SearchAmazonAsync(new AmazonSearchRequest
            {
                Query = "cable",
                Domain = "com.au",
                ZipCode = "2000",
                Currency = "AUD",
                Device = "mobile",
                StartPage = 3,
                Pages = 2,
                MerchantId = "merchant-123",
                AutoselectVariant = true,
                LightRequest = false,
                SortBy = "price_low_to_high",
                AdditionalParameters = { ["new_option"] = "future" }
            });
        }

        [TestMethod]
        public async Task SpecializedApis_InvalidRequests_FailsBeforeNetworkAccess()
        {
            using RecordingHandler handler = new RecordingHandler((request, token) => throw new AssertFailedException("No request expected."));
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);

            await Assert.ThrowsAsync<ArgumentNullException>(() => client.GetAmazonProductAsync(null!));
            await Assert.ThrowsAsync<ArgumentException>(() => client.GetAmazonPricingAsync(new AmazonPricingRequest { Asin = " " }));
            await Assert.ThrowsAsync<ArgumentException>(() => client.GetWalmartProductAsync(new WalmartProductRequest()));
            await Assert.ThrowsAsync<ArgumentException>(() => client.QueryChatGptAsync(new ChatGptRequest()));
            await Assert.ThrowsAsync<ArgumentException>(() => client.QueryGeminiAsync(new GeminiRequest()));
            await Assert.ThrowsAsync<ArgumentException>(() => client.GetYouTubeMetadataAsync(new YouTubeMetadataRequest()));
            await Assert.ThrowsAsync<ArgumentException>(() => client.GetYouTubeSubtitlesAsync(new YouTubeSubtitlesRequest()));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.SearchAmazonAsync(new AmazonSearchRequest { Query = "test", Pages = 0 }));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.SearchWalmartAsync(new WalmartSearchRequest { Query = "test", StartPage = 0 }));
            Assert.AreEqual(0, handler.Calls);
        }

        [TestMethod]
        [DataRow("http://proxy.scrapingbee.com:8886/")]
        [DataRow("https://proxy.scrapingbee.com:8887/")]
        [DataRow("socks5://socks.scrapingbee.com:8888/")]
        public void CreateProxy_EncodedOptions_PreservesEndpointCredentialsAndValues(string endpoint)
        {
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key");
            WebProxy proxy = client.CreateProxy(new ProxyOptions
            {
                Endpoint = new Uri(endpoint),
                Parameters = new ScrapeOptions
                {
                    RenderJs = false,
                    Cookies = "name=value & other=世界",
                    ExtractRules = new JObject { ["title"] = "h1" },
                    SessionId = 123
                }
            });
            NetworkCredential credential = proxy.Credentials!.GetCredential(new Uri(endpoint), "Basic")!;
            NameValueCollection query = new Universal.Common.UriBuilder("http://localhost/") { Query = credential.Password }.QueryParameters;

            Assert.AreEqual(new Uri(endpoint), proxy.Address);
            Assert.AreEqual("test-key", credential.UserName);
            Assert.AreEqual("false", query["render_js"]);
            Assert.AreEqual("name=value & other=世界", query["cookies"]);
            Assert.AreEqual("h1", JObject.Parse(query["extract_rules"]!)["title"]!.Value<string>());
            Assert.AreEqual("123", query["session_id"]);
            Assert.IsNull(query["url"]);
            Assert.IsNull(query["api_key"]);
        }

        [TestMethod]
        public void CreateProxy_DefaultOptions_PreservesServiceDefaults()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key");
            WebProxy proxy = client.CreateProxy(new ProxyOptions());
            NetworkCredential credential = proxy.Credentials!.GetCredential(ProxyOptions.HttpEndpoint, "Basic")!;

            Assert.AreEqual(ProxyOptions.HttpEndpoint, proxy.Address);
            Assert.AreEqual(string.Empty, credential.Password);
        }

        [TestMethod]
        public void CreateProxy_InvalidEndpointOrAuthenticationOverride_Throws()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key");
            Assert.Throws<ArgumentException>(() => client.CreateProxy(new ProxyOptions { Endpoint = new Uri("ftp://example.com") }));
            Assert.Throws<ArgumentException>(() => client.CreateProxy(new ProxyOptions { Endpoint = new Uri("http://example.com/path") }));
            Assert.Throws<ArgumentException>(() => client.CreateProxy(new ProxyOptions { Parameters = new ScrapeOptions { AdditionalParameters = { ["api_key"] = "override" } } }));
            client.Dispose();
            Assert.Throws<ObjectDisposedException>(() => client.CreateProxy(new ProxyOptions()));
        }
    }
}
