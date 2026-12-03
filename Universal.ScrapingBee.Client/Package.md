# Universal.ScrapingBee.Client

A .NET Standard 2.0 client for the [ScrapingBee API](https://www.scrapingbee.com/documentation/), licensed under CC0-1.0. Covers HTML scraping, extraction, JavaScript scenarios, screenshots, Google Search, Fast Search, Amazon, Walmart, ChatGPT, Gemini, YouTube, proxy configuration, and account usage.

```csharp
using Universal.ScrapingBee.Client;

using ScrapingBeeClient client = new ScrapingBeeClient("YOUR_API_KEY");
string markdown = await client.ScrapeTextAsync(new ScrapeRequest
{
    Url = "https://example.com",
    ReturnPageMarkdown = true
});
```

Options left null use the service defaults, including JavaScript rendering. Set `RenderJs = false` for plain HTTP scraping. `ExtractRules`, `AiExtractRules`, and `JsScenario` accept `JObject` values matching the provider's documented JSON. `ScrapeJsonAsync<T>` deserializes JSON output into your chosen type; it does not enable `JsonResponse` automatically.

```csharp
using HttpResponseMessage response = await client.ScrapeAsync(new ScrapeRequest
{
    Url = "https://example.com",
    Screenshot = true,
    RenderJs = true
});
byte[] png = await response.Content.ReadAsByteArrayAsync();
```

The caller disposes raw responses. Text and JSON methods dispose responses internally. Request `Content` and injected `HttpClient` instances remain caller-owned. Supply `Method = HttpMethod.Post` or `HttpMethod.Put` and `Content` for target request bodies. `Headers` contains unprefixed target headers; the client adds `Spb-` and enables forwarding unless explicitly configured otherwise.

The specialized APIs return the provider's `JObject`, preserving optional fields and endpoint-specific result shapes:

| API | Client operations | Request types |
|---|---|---|
| Google and Fast Search | `SearchGoogleAsync`, `FastSearchAsync` | `GoogleSearchRequest`, `FastSearchRequest` |
| Amazon | `SearchAmazonAsync`, `GetAmazonProductAsync`, `GetAmazonPricingAsync` | `AmazonSearchRequest`, `AmazonProductRequest`, `AmazonPricingRequest` |
| Walmart | `SearchWalmartAsync`, `GetWalmartProductAsync` | `WalmartSearchRequest`, `WalmartProductRequest` |
| ChatGPT and Gemini | `QueryChatGptAsync`, `QueryGeminiAsync` | `ChatGptRequest`, `GeminiRequest` |
| YouTube | `SearchYouTubeAsync`, `GetYouTubeMetadataAsync`, `GetYouTubeSubtitlesAsync` | `YouTubeSearchRequest`, `YouTubeMetadataRequest`, `YouTubeSubtitlesRequest` |

Amazon product lookup accepts an ASIN in `Query`; pricing uses `Asin`. Amazon domain values are suffixes such as `com` or `com.au`. Use `ZipCode` rather than `Country` when the requested country matches the domain. Walmart product lookup uses `ProductId`. Amazon and Walmart screenshot output remains in the provider response; it is not converted into the HTML API's raw screenshot format.

YouTube subtitles are returned as JSON grouped by origin and language. An unavailable requested subtitle language returns HTTP 404. ChatGPT and Gemini citations are optional and depend on the service and prompt. Request options left null use the service defaults. `AdditionalParameters` supports other provider query options on request types that expose it.

`GetUsageAsync()` returns credit and concurrency usage. The inherited `HttpResponseReceived` event provides access to response headers, including credit cost and request identifiers, for JSON-returning operations.

## Proxy mode

`ScrapeOptions` contains the HTML options shared by `ScrapeRequest` and proxy credentials. `CreateProxy` uses the client's API key as the proxy username and encodes the options as its password. It returns a `WebProxy` for a consumer-owned transport:

```csharp
using HttpClientHandler handler = new HttpClientHandler
{
    Proxy = client.CreateProxy(new ProxyOptions
    {
        Endpoint = ProxyOptions.HttpEndpoint,
        Parameters = new ScrapeOptions { RenderJs = false }
    }),
    UseProxy = true
};
using HttpClient transport = new HttpClient(handler);
string html = await transport.GetStringAsync("http://httpbin.org/html");
```

`ProxyOptions.HttpEndpoint`, `HttpsEndpoint`, and `Socks5Endpoint` contain the documented service endpoints. HTTPS-proxy and SOCKS5 support depend on the consuming runtime and HTTP handler; the package does not implement those protocols itself. ScrapingBee proxy mode intercepts target TLS. For HTTPS targets, configure certificate trust or validation on the consuming handler according to your application's policy. The client does not change certificate validation globally or on supplied transports.

## HTTP behavior

Authentication uses a bearer header. Each operation makes one attempt; callers supply retry policies. `ScrapingBeeException` extends `Universal.Common.Net.Http.HttpException` and preserves the status, response body in `Content`, and response/content headers in `Headers`. With `TransparentStatusCode = true`, unsuccessful target statuses also throw. Hosts control how failure details are recorded or exposed.

The default client owns its transport and uses a three-minute transport timeout. Injected transports retain their settings and lifetime. All network methods accept cancellation tokens. The client also exposes the standard `HttpServiceClient` pipeline hooks.

Build and test with the .NET 11 SDK:

```shell
dotnet build Universal.ScrapingBee.slnx -c Release
dotnet test Universal.ScrapingBee.slnx --filter TestCategory!=Live
dotnet test Universal.ScrapingBee.slnx --filter TestCategory=Live
```

Live tests use the account key in their source and consume API credits. The suite runs them sequentially and covers each API operation, extraction and rendering behavior, and all three documented proxy endpoints. Outcomes depend on the live provider and target sites. The account usage endpoint permits six calls per minute.
