using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Universal.ScrapingBee.Client
{
    [TestClass]
    public partial class ScrapingBeeClientTests
    {
        [TestMethod]
        public async Task ScrapeAsync_ComplexParameters_EncodesValuesOnceAndPreservesServiceDefaults()
        {
            string targetUrl = "https://example.com/path?q=a%2Bb&other=hello%20world#section";
            using RecordingHandler handler = new RecordingHandler((request, token) =>
            {
                System.Collections.Specialized.NameValueCollection query = new Universal.Common.UriBuilder(request.RequestUri!).QueryParameters;
                Assert.AreEqual(targetUrl, query["url"]);
                Assert.AreEqual("false", query["render_js"]);
                Assert.IsNull(query["premium_proxy"]);
                Assert.IsNull(query["api_key"]);
                Assert.AreEqual("Bearer", request.Headers.Authorization!.Scheme);
                Assert.AreEqual("test-key", request.Headers.Authorization.Parameter);
                Assert.AreEqual("#content > h1", JObject.Parse(query["extract_rules"]!)["title"]!.Value<string>());
                Assert.AreEqual("hello & 世界", query["tag"]);
                Assert.AreEqual("value", query["new_option"]);
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("page") });
            });
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);

            string content = await client.ScrapeTextAsync(new ScrapeRequest
            {
                Url = targetUrl,
                RenderJs = false,
                ExtractRules = new JObject { ["title"] = "#content > h1" },
                Tag = "hello & 世界",
                AdditionalParameters = { ["new_option"] = "value" }
            });

            Assert.AreEqual("page", content);
            Assert.AreEqual(1, handler.Calls);
        }

        [TestMethod]
        public async Task ScrapeAsync_PostWithHeaders_PreservesBodyAndBorrowedContent()
        {
            using TrackingContent body = new TrackingContent("{\"query\":\"hello\"}", "application/json");
            using RecordingHandler handler = new RecordingHandler(async (request, token) =>
            {
                Assert.AreEqual(HttpMethod.Post, request.Method);
                Assert.AreEqual("true", new Universal.Common.UriBuilder(request.RequestUri!).QueryParameters["forward_headers"]);
                Assert.AreEqual("en-AU", request.Headers.GetValues("Spb-Accept-Language").Single());
                Assert.AreEqual("application/json", request.Content!.Headers.ContentType!.MediaType);
                Assert.AreEqual("{\"query\":\"hello\"}", await request.Content.ReadAsStringAsync(token));
                request.Content.Dispose();
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("done") };
            });
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);

            await client.ScrapeTextAsync(new ScrapeRequest
            {
                Url = "https://example.com",
                Method = HttpMethod.Post,
                Content = body,
                Headers = { ["Accept-Language"] = "en-AU" }
            });

            Assert.IsFalse(body.IsDisposed);
            Assert.AreEqual("{\"query\":\"hello\"}", await body.ReadAsStringAsync());
        }

        [TestMethod]
        public async Task ScrapeAsync_PureHeaderForwarding_DoesNotEnableMixedForwarding()
        {
            using RecordingHandler handler = new RecordingHandler((request, token) =>
            {
                System.Collections.Specialized.NameValueCollection query = new Universal.Common.UriBuilder(request.RequestUri!).QueryParameters;
                Assert.AreEqual("true", query["forward_headers_pure"]);
                Assert.IsNull(query["forward_headers"]);
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("done") });
            });
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);
            await client.ScrapeTextAsync(new ScrapeRequest
            {
                Url = "https://example.com",
                ForwardHeadersPure = true,
                Headers = { ["Accept-Language"] = "en-AU" }
            });
        }

        [TestMethod]
        public async Task SearchGoogleAsync_NonEnglishCulture_UsesInvariantNumbersAndCorrectEndpoint()
        {
            CultureInfo originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
                using RecordingHandler handler = new RecordingHandler((request, token) =>
                {
                    Assert.AreEqual("/api/v1/google", request.RequestUri!.AbsolutePath);
                    System.Collections.Specialized.NameValueCollection query = new Universal.Common.UriBuilder(request.RequestUri).QueryParameters;
                    Assert.AreEqual("-33.86", query["latitude"]);
                    Assert.AreEqual("12.5", query["min_price"]);
                    Assert.AreEqual("a+b & c", query["search"]);
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("{\"organic_results\":[],\"new_section\":{\"date\":\"2026-01-01T00:00:00Z\"}}")
                    });
                });
                using HttpClient transport = new HttpClient(handler);
                using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);

                JObject result = await client.SearchGoogleAsync(new GoogleSearchRequest { Search = "a+b & c", Latitude = -33.86, MinPrice = 12.5m });

                Assert.AreEqual(JTokenType.String, result["new_section"]!["date"]!.Type);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        [TestMethod]
        public async Task FastSearchAsync_CustomBaseUriWithoutTrailingSlash_PreservesBasePath()
        {
            using RecordingHandler handler = new RecordingHandler((request, token) =>
            {
                Assert.AreEqual("https://example.com/custom/v1/fast_search", request.RequestUri!.GetLeftPart(UriPartial.Path));
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"results\":[]}") });
            });
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", new Uri("https://example.com/custom/v1"), transport);
            await client.FastSearchAsync(new FastSearchRequest { Search = "test" });
        }

        [TestMethod]
        public async Task ScrapeAsync_BinaryResponse_PreservesBytesAndTransfersResponseOwnership()
        {
            byte[] bytes = { 137, 80, 78, 71, 0, 255, 128 };
            using RecordingHandler handler = new RecordingHandler((request, token) => Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) }));
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);

            using HttpResponseMessage response = await client.ScrapeAsync(new ScrapeRequest { Url = "https://example.com", Screenshot = true });
            CollectionAssert.AreEqual(bytes, await response.Content.ReadAsByteArrayAsync());
        }

        [TestMethod]
        public async Task ScrapeAsync_ServiceFailure_PreservesContextDisposesResponseAndDoesNotRetry()
        {
            TrackingContent content = new TrackingContent("{\"message\":\"rate limited\"}", "application/json");
            using RecordingHandler handler = new RecordingHandler((request, token) =>
            {
                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.TooManyRequests) { Content = content };
                response.Headers.Add("Spb-request-id", "request-123");
                response.Headers.Add("Retry-After", "2");
                return Task.FromResult(response);
            });
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);

            ScrapingBeeException exception = await Assert.ThrowsAsync<ScrapingBeeException>(() => client.ScrapeAsync(new ScrapeRequest { Url = "https://example.com" }));

            Assert.AreEqual(429, exception.StatusCode);
            Assert.AreEqual("{\"message\":\"rate limited\"}", exception.Content);
            Assert.AreEqual("request-123", exception.Headers["spb-request-id"].Single());
            Assert.AreEqual("application/json; charset=utf-8", exception.Headers["Content-Type"].Single());
            Assert.AreEqual(1, handler.Calls);
            Assert.IsTrue(content.IsDisposed);
        }

        [TestMethod]
        public async Task GetUsageAsync_Response_DisposesContentAndPreservesUnspecifiedRenewalTime()
        {
            TrackingContent content = new TrackingContent("{\"max_api_credit\":1000,\"used_api_credit\":12,\"max_concurrency\":5,\"current_concurrency\":0,\"renewal_subscription_date\":\"2026-12-18T10:05:58.134716\"}", "application/json");
            using RecordingHandler handler = new RecordingHandler((request, token) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = content }));
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);

            Usage usage = await client.GetUsageAsync();

            Assert.AreEqual(1000L, usage.MaxApiCredit);
            Assert.AreEqual(12L, usage.UsedApiCredit);
            Assert.AreEqual(DateTimeKind.Unspecified, usage.RenewalSubscriptionDate!.Value.Kind);
            Assert.IsTrue(content.IsDisposed);
        }

        [TestMethod]
        public async Task ScrapeJsonAsync_NullResponse_ThrowsInsteadOfReturningInvalidResult()
        {
            using RecordingHandler handler = new RecordingHandler((request, token) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("null") }));
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);

            await Assert.ThrowsAsync<JsonSerializationException>(() => client.ScrapeJsonAsync<JObject>(new ScrapeRequest { Url = "https://example.com" }));
        }

        [TestMethod]
        public async Task GetUsageAsync_CancellationDuringSend_PropagatesWithoutRetry()
        {
            using CancellationTokenSource source = new CancellationTokenSource();
            using RecordingHandler handler = new RecordingHandler(async (request, token) =>
            {
                source.Cancel();
                await Task.Delay(Timeout.Infinite, token);
                return new HttpResponseMessage(HttpStatusCode.OK);
            });
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);

            await Assert.ThrowsAsync<OperationCanceledException>(() => client.GetUsageAsync(source.Token));
            Assert.AreEqual(1, handler.Calls);
        }

        [TestMethod]
        public async Task GetUsageAsync_AlreadyCancelled_DoesNotSendRequest()
        {
            using RecordingHandler handler = new RecordingHandler((request, token) => throw new AssertFailedException("No request expected."));
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);
            await Assert.ThrowsAsync<OperationCanceledException>(() => client.GetUsageAsync(new CancellationToken(true)));
            Assert.AreEqual(0, handler.Calls);
        }

        [TestMethod]
        public async Task Dispose_BorrowedTransport_RemainsUsableAndClientRejectsFurtherCalls()
        {
            using RecordingHandler handler = new RecordingHandler((request, token) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") }));
            using HttpClient transport = new HttpClient(handler);
            ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);
            await client.GetUsageAsync();
            client.Dispose();
            client.Dispose();

            await Assert.ThrowsAsync<ObjectDisposedException>(() => client.GetUsageAsync());
            using HttpResponseMessage response = await transport.GetAsync("https://example.com");
            Assert.IsFalse(handler.IsDisposed);
        }

        [TestMethod]
        public async Task Dispose_OwnedTransport_DisposesItBeforeAndAfterFirstUse()
        {
            ScrapingBeeClient unusedClient = new ScrapingBeeClient("test-key");
            unusedClient.Dispose();
            await Assert.ThrowsAsync<ObjectDisposedException>(() => unusedClient.GetUsageAsync());

            ScrapingBeeClient client = new ScrapingBeeClient("test-key");
            HttpClient transport = client.HttpClient;
            client.Dispose();
            await Assert.ThrowsAsync<ObjectDisposedException>(() => transport.GetAsync("https://example.com"));
        }

        [TestMethod]
        public async Task ScrapeAsync_InvalidInputs_FailsBeforeSending()
        {
            using RecordingHandler handler = new RecordingHandler((request, token) => throw new AssertFailedException("No request expected."));
            using HttpClient transport = new HttpClient(handler);
            using ScrapingBeeClient client = new ScrapingBeeClient("test-key", transport);
            await Assert.ThrowsAsync<ArgumentException>(() => client.ScrapeAsync(new ScrapeRequest { Url = "file:///test" }));
            await Assert.ThrowsAsync<ArgumentException>(() => client.ScrapeAsync(new ScrapeRequest { Url = "https://example.com", Method = HttpMethod.Delete }));
            await Assert.ThrowsAsync<ArgumentException>(() => client.FastSearchAsync(new FastSearchRequest { Search = " " }));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.SearchGoogleAsync(new GoogleSearchRequest { Search = "test", Page = 0 }));
            Assert.AreEqual(0, handler.Calls);
        }

        private class RecordingHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _send;
            public int Calls { get; private set; }
            public bool IsDisposed { get; private set; }

            public RecordingHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send)
            {
                _send = send;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Calls++;
                return _send(request, cancellationToken);
            }

            protected override void Dispose(bool disposing)
            {
                IsDisposed = true;
                base.Dispose(disposing);
            }
        }

        private class TrackingContent : StringContent
        {
            public bool IsDisposed { get; private set; }

            public TrackingContent(string content, string mediaType) : base(content, Encoding.UTF8, mediaType)
            {
            }

            protected override void Dispose(bool disposing)
            {
                IsDisposed = true;
                base.Dispose(disposing);
            }
        }
    }
}
