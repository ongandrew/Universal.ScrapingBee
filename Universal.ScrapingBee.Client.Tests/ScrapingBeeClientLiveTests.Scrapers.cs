using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    public partial class ScrapingBeeClientLiveTests
    {
        [TestMethod]
        [TestCategory("Scrapers")]
        public async Task SearchAmazonAsync_PublicQuery_ReturnsProducts()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.SearchAmazonAsync(new AmazonSearchRequest { Query = "usb c cable", LightRequest = true });
            JArray products = (JArray)result["products"]!;

            Assert.IsNotNull(products);
            Assert.IsTrue(products.Any(product => !string.IsNullOrWhiteSpace(product["asin"]?.Value<string>())
                && !string.IsNullOrWhiteSpace(product["title"]?.Value<string>())));
        }

        [TestMethod]
        [TestCategory("Scrapers")]
        public async Task GetAmazonProductAsync_PublicAsin_ReturnsProductDetails()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.GetAmazonProductAsync(new AmazonProductRequest { Query = "B087TXHLVQ", LightRequest = true });

            Assert.AreEqual("B087TXHLVQ", result["asin"]!.Value<string>());
            Assert.IsFalse(string.IsNullOrWhiteSpace(result["title"]?.Value<string>()));
        }

        [TestMethod]
        [TestCategory("Scrapers")]
        public async Task GetAmazonPricingAsync_PublicAsin_ReturnsPricingData()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.GetAmazonPricingAsync(new AmazonPricingRequest { Asin = "B087TXHLVQ", LightRequest = true });

            Assert.AreEqual("B087TXHLVQ", result["asin"]!.Value<string>());
            Assert.IsNotNull(result["pricing"] as JArray);
        }

        [TestMethod]
        [TestCategory("Scrapers")]
        public async Task SearchWalmartAsync_PublicQuery_ReturnsProducts()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.SearchWalmartAsync(new WalmartSearchRequest { Query = "notebook", LightRequest = true });
            JArray products = (JArray)result["products"]!;

            Assert.IsNotNull(products);
            Assert.IsTrue(products.Any(product => !string.IsNullOrWhiteSpace(product["id"]?.Value<string>())
                && !string.IsNullOrWhiteSpace(product["title"]?.Value<string>())));
        }

        [TestMethod]
        [TestCategory("Scrapers")]
        public async Task GetWalmartProductAsync_PublicProductId_ReturnsProductDetails()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject search = await client.SearchWalmartAsync(new WalmartSearchRequest { Query = "notebook", LightRequest = true });
            JArray products = (JArray)search["products"]!;
            Assert.IsNotNull(products);
            JObject product = products.OfType<JObject>().First(item => !string.IsNullOrWhiteSpace(item["id"]?.Value<string>()));
            string productId = product["id"]!.Value<string>()!;
            JObject result = await client.GetWalmartProductAsync(new WalmartProductRequest { ProductId = productId, LightRequest = true });

            Assert.AreEqual(productId, result["id"]!.Value<string>());
            Assert.IsFalse(string.IsNullOrWhiteSpace(result["title"]?.Value<string>()));
        }

        [TestMethod]
        [TestCategory("Scrapers")]
        public async Task QueryChatGptAsync_SimplePrompt_ReturnsAnswerAndHtml()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.QueryChatGptAsync(new ChatGptRequest { Prompt = "What is 2 plus 2? Answer with the digit only.", AddHtml = true });

            StringAssert.Contains(result["results_text"]!.Value<string>()!, "4");
            Assert.IsFalse(string.IsNullOrWhiteSpace(result["results_markdown"]?.Value<string>()));
            Assert.IsFalse(string.IsNullOrWhiteSpace(result["full_html"]?.Value<string>()));
        }

        [TestMethod]
        [TestCategory("Scrapers")]
        public async Task QueryGeminiAsync_SimplePrompt_ReturnsAnswer()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.QueryGeminiAsync(new GeminiRequest { Prompt = "What is 2 plus 2? Answer with the digit only." });

            StringAssert.Contains(result["results_text"]!.Value<string>()!, "4");
            Assert.IsFalse(string.IsNullOrWhiteSpace(result["results_markdown"]?.Value<string>()));
        }

        [TestMethod]
        [TestCategory("Scrapers")]
        public async Task SearchYouTubeAsync_PublicQuery_ReturnsVideos()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.SearchYouTubeAsync(new YouTubeSearchRequest { Search = "python tutorial" });
            JArray results = (JArray)result["results"]!;

            Assert.IsNotNull(results);
            Assert.IsGreaterThan(0, results.Count);
            Assert.IsTrue(results.OfType<JObject>().Any(item => !string.IsNullOrWhiteSpace(item["videoId"]?.Value<string>())));
        }

        [TestMethod]
        [TestCategory("Scrapers")]
        public async Task GetYouTubeMetadataAsync_PublicVideo_ReturnsMetadata()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.GetYouTubeMetadataAsync(new YouTubeMetadataRequest { VideoId = "jNQXAC9IVRw" });

            Assert.AreEqual("jNQXAC9IVRw", result["video_id"]!.Value<string>());
            Assert.AreEqual("Me at the zoo", result["title"]!.Value<string>());
            Assert.IsGreaterThan(0, result["duration"]!.Value<int>());
        }

        [TestMethod]
        [TestCategory("Scrapers")]
        public async Task GetYouTubeSubtitlesAsync_PublicVideo_ReturnsSubtitleSegments()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.GetYouTubeSubtitlesAsync(new YouTubeSubtitlesRequest { VideoId = "jNQXAC9IVRw", Language = "en" });
            JObject subtitles = (JObject)result["subtitles"]!;

            Assert.IsNotNull(subtitles);
            Assert.IsTrue(subtitles.Descendants().OfType<JProperty>()
                .Any(property => property.Name == "text" && !string.IsNullOrWhiteSpace(property.Value.Value<string>())));
        }

        [TestMethod]
        [TestCategory("Proxy")]
        [DataRow("http")]
        [DataRow("https")]
        [DataRow("socks5")]
        public async Task CreateProxy_DocumentedEndpoint_ScrapesThroughProxy(string protocol)
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            Uri endpoint = protocol switch
            {
                "http" => ProxyOptions.HttpEndpoint,
                "https" => ProxyOptions.HttpsEndpoint,
                _ => ProxyOptions.Socks5Endpoint
            };
            using HttpClientHandler handler = new HttpClientHandler
            {
                Proxy = client.CreateProxy(new ProxyOptions
                {
                    Endpoint = endpoint,
                    Parameters = new ScrapeOptions { RenderJs = false }
                }),
                UseProxy = true,
                // ScrapingBee proxy mode intercepts target TLS; this policy is confined to the test transport.
                ServerCertificateCustomValidationCallback = (request, certificate, chain, errors) => true
            };
            using HttpClient transport = new HttpClient(handler) { Timeout = TimeSpan.FromMinutes(3) };
            using HttpResponseMessage response = await transport.GetAsync("https://httpbin.org/anything?client=Universal.ScrapingBee");
            response.EnsureSuccessStatusCode();
            JObject result = JObject.Parse(await response.Content.ReadAsStringAsync());

            Assert.AreEqual("Universal.ScrapingBee", result["args"]!["client"]!.Value<string>());
        }
    }
}
