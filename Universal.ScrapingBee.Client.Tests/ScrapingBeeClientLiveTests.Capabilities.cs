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
        [TestCategory("Capabilities")]
        public async Task ScrapeJsonAsync_AiExtractionRules_ReturnsPageHeading()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.ScrapeJsonAsync<JObject>(new ScrapeRequest
            {
                Url = "https://httpbin.org/html",
                RenderJs = false,
                AiSelector = "h1",
                AiExtractRules = new JObject { ["heading"] = "The exact text of the page heading" }
            });

            Assert.AreEqual("Herman Melville - Moby-Dick", result["heading"]!.Value<string>());
        }

        [TestMethod]
        [TestCategory("Capabilities")]
        public async Task ScrapeTextAsync_AiQuery_ReturnsRelevantAnswer()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            string result = await client.ScrapeTextAsync(new ScrapeRequest
            {
                Url = "https://httpbin.org/html",
                RenderJs = false,
                AiSelector = "h1",
                AiQuery = "Return the exact text of the heading, without explanation."
            });

            StringAssert.Contains(result, "Moby-Dick");
        }

        [TestMethod]
        [TestCategory("Capabilities")]
        public async Task ScrapeJsonAsync_CookiesAndSession_PreservesCookieAndOriginAcrossRequests()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            ScrapeRequest request = new ScrapeRequest
            {
                Url = "https://httpbin.org/anything",
                RenderJs = false,
                Cookies = "client=Universal.ScrapingBee",
                SessionId = 810746
            };
            JObject first = await client.ScrapeJsonAsync<JObject>(request);
            JObject second = await client.ScrapeJsonAsync<JObject>(request);

            StringAssert.Contains(first["headers"]!["Cookie"]!.Value<string>()!, "client=Universal.ScrapingBee");
            Assert.IsFalse(string.IsNullOrWhiteSpace(first["origin"]?.Value<string>()));
            Assert.AreEqual(first["origin"]!.Value<string>(), second["origin"]!.Value<string>());
        }

        [TestMethod]
        [TestCategory("Capabilities")]
        public async Task ScrapeAsync_AutoMode_RespectsCreditLimitAndReturnsContent()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            using HttpResponseMessage response = await client.ScrapeAsync(new ScrapeRequest
            {
                Url = "https://httpbin.org/html",
                Mode = "auto",
                MaxCost = 5
            });

            StringAssert.Contains(await response.Content.ReadAsStringAsync(), "Herman Melville - Moby-Dick");
            Assert.IsTrue(response.Headers.TryGetValues("Spb-auto-cost", out System.Collections.Generic.IEnumerable<string>? values));
            int credits = int.Parse(values!.Single(), System.Globalization.CultureInfo.InvariantCulture);
            Assert.IsTrue(credits >= 0 && credits <= 5);
        }

        [TestMethod]
        [TestCategory("Capabilities")]
        public async Task ScrapeAsync_TransparentTargetNotFound_PreservesTargetStatus()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            ScrapingBeeException exception = await Assert.ThrowsAsync<ScrapingBeeException>(() => client.ScrapeAsync(new ScrapeRequest
            {
                Url = "https://httpbin.org/status/404",
                RenderJs = false,
                TransparentStatusCode = true
            }));

            Assert.AreEqual(404, exception.StatusCode);
        }

        [TestMethod]
        [TestCategory("Capabilities")]
        public async Task ScrapeJsonAsync_ScreenshotEnvelope_ReturnsBase64PngAndPageContent()
        {
            using ScrapingBeeClient client = new ScrapingBeeClient(ApiKey);
            JObject result = await client.ScrapeJsonAsync<JObject>(new ScrapeRequest
            {
                Url = "https://httpbin.org/html",
                RenderJs = true,
                JsonResponse = true,
                Screenshot = true,
                ScreenshotSelector = "h1",
                WaitFor = "//h1"
            });
            byte[] screenshot = Convert.FromBase64String(result["screenshot"]!.Value<string>()!);

            CollectionAssert.AreEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, screenshot.Take(8).ToArray());
            StringAssert.Contains(result["body"]!.Value<string>()!, "Herman Melville - Moby-Dick");
        }
    }
}
