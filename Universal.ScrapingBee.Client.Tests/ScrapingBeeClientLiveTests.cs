using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    [TestClass]
    [TestCategory("Live")]
    [DoNotParallelize]
    public partial class ScrapingBeeClientLiveTests
    {
        private const string ApiKey = "82Q360U0UMFDDVJN71VLDTDZW3850LKZAG4S0NMNC1IWPZSM3MZA39HBJYL9B5X7MHKW0N9OY4EJY0QL";

        [TestMethod]
        public async Task GetUsageAsync_ValidAccount_ReturnsCreditAndConcurrencyLimits()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            Usage usage = await client.GetUsageAsync();

            Assert.IsGreaterThan(0L, usage.MaxApiCredit);
            Assert.IsGreaterThanOrEqualTo(0L, usage.UsedApiCredit);
            Assert.IsGreaterThan(0, usage.MaxConcurrency);
        }

        [TestMethod]
        public async Task ScrapeAsync_StaticPage_ReturnsHtmlAndProviderHeaders()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            using HttpResponseMessage response = await client.ScrapeAsync(new ScrapeRequest
            {
                Url = "https://httpbin.org/html",
                RenderJs = false
            });
            string content = await response.Content.ReadAsStringAsync();

            StringAssert.Contains(content, "Herman Melville - Moby-Dick");
            Assert.IsTrue(response.Headers.Contains("Spb-cost"));
            Assert.IsTrue(response.Headers.Contains("Spb-resolved-url"));
        }

        [TestMethod]
        public async Task ScrapeTextAsync_MarkdownRequested_ReturnsReadablePage()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            string markdown = await client.ScrapeTextAsync(new ScrapeRequest
            {
                Url = "https://httpbin.org/html",
                RenderJs = false,
                ReturnPageMarkdown = true
            });

            StringAssert.Contains(markdown, "Herman Melville - Moby-Dick");
            StringAssert.Contains(markdown, "blacksmith");
            Assert.IsFalse(markdown.Contains("<html", StringComparison.OrdinalIgnoreCase));
        }

        [TestMethod]
        public async Task ScrapeJsonAsync_ExtractionRules_ReturnsSelectedFields()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.ScrapeJsonAsync<JObject>(new ScrapeRequest
            {
                Url = "https://httpbin.org/html",
                RenderJs = false,
                ExtractRules = new JObject { ["heading"] = "h1", ["paragraph"] = new JObject { ["selector"] = "p", ["output"] = "text" } }
            });

            Assert.AreEqual("Herman Melville - Moby-Dick", result["heading"]!.Value<string>());
            StringAssert.Contains(result["paragraph"]!.Value<string>()!, "blacksmith");
        }

        [TestMethod]
        public async Task ScrapeJsonAsync_JavaScriptScenario_ReturnsModifiedDom()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.ScrapeJsonAsync<JObject>(new ScrapeRequest
            {
                Url = "https://httpbin.org/html",
                RenderJs = true,
                JsScenario = new JObject
                {
                    ["instructions"] = new JArray(new JObject { ["evaluate"] = "document.querySelector('h1').textContent = 'Scenario executed';" })
                },
                ExtractRules = new JObject { ["heading"] = "h1" }
            });

            Assert.AreEqual("Scenario executed", result["heading"]!.Value<string>());
        }

        [TestMethod]
        public async Task ScrapeAsync_ScreenshotRequested_ReturnsPngBytes()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            using HttpResponseMessage response = await client.ScrapeAsync(new ScrapeRequest
            {
                Url = "https://httpbin.org/html",
                RenderJs = true,
                Screenshot = true
            });
            byte[] bytes = await response.Content.ReadAsByteArrayAsync();

            CollectionAssert.AreEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, bytes.Take(8).ToArray());
        }

        [TestMethod]
        public async Task SearchGoogleAsync_SpecificQuery_ReturnsRelevantResults()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.SearchGoogleAsync(new GoogleSearchRequest { Search = "site:iana.org example domains", LightRequest = true });

            JArray organicResults = (JArray)result["organic_results"]!;
            Assert.IsNotNull(organicResults, "Expected Google organic_results.");
            Assert.IsTrue(organicResults.Any(item => Uri.TryCreate(item["url"]?.Value<string>(), UriKind.Absolute, out Uri? uri)
                && (uri.Host == "iana.org" || uri.Host.EndsWith(".iana.org", StringComparison.OrdinalIgnoreCase))));
        }

        [TestMethod]
        public async Task FastSearchAsync_SpecificQuery_ReturnsRelevantResults()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.FastSearchAsync(new FastSearchRequest { Search = "site:iana.org example domains" });

            JArray organicResults = (JArray)result["organic"]!;
            Assert.IsNotNull(organicResults, "Expected Fast Search organic results.");
            Assert.IsTrue(organicResults.Any(item => Uri.TryCreate(item["link"]?.Value<string>(), UriKind.Absolute, out Uri? uri)
                && (uri.Host == "iana.org" || uri.Host.EndsWith(".iana.org", StringComparison.OrdinalIgnoreCase))));
        }

        [TestMethod]
        [DataRow("POST")]
        [DataRow("PUT")]
        public async Task ScrapeJsonAsync_RequestBodyWithTargetHeaders_ForwardsBodyAndHeaders(string method)
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            using StringContent content = new StringContent("{\"message\":\"ScrapingBee integration test\"}", Encoding.UTF8, "application/json");
            JObject result = await client.ScrapeJsonAsync<JObject>(new ScrapeRequest
            {
                Url = "https://httpbin.org/anything",
                RenderJs = false,
                Method = new HttpMethod(method),
                Content = content,
                Headers = { ["X-Client-Test"] = "Universal.ScrapingBee" }
            });

            Assert.AreEqual(method, result["method"]!.Value<string>());
            Assert.AreEqual("ScrapingBee integration test", result["json"]!["message"]!.Value<string>());
            Assert.AreEqual("Universal.ScrapingBee", result["headers"]!["X-Client-Test"]!.Value<string>());
        }

        [TestMethod]
        public async Task ScrapeJsonAsync_JsonEnvelope_PreservesBodyAndStatus()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.ScrapeJsonAsync<JObject>(new ScrapeRequest
            {
                Url = "https://httpbin.org/html",
                RenderJs = false,
                JsonResponse = true
            });

            StringAssert.Contains(result["body"]!.Value<string>()!, "Herman Melville - Moby-Dick");
            Assert.AreEqual(200, result["initial-status-code"]!.Value<int>());
        }

        [TestMethod]
        public async Task GetUsageAsync_InvalidKey_ThrowsWithProviderFailureDetails()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient("invalid-test-key");
            ScrapingBeeException exception = await Assert.ThrowsAsync<ScrapingBeeException>(() => client.GetUsageAsync());

            Assert.AreEqual(401, exception.StatusCode);
            Assert.IsFalse(string.IsNullOrWhiteSpace(exception.Content.ToString()));
        }
    }
}
