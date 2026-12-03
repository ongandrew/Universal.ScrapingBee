# Universal.ScrapingBee.Client

A .NET Standard 2.0 client for the [ScrapingBee API](https://www.scrapingbee.com/documentation/). Supports page scraping, Markdown, text, CSS/XPath and AI extraction, JavaScript scenarios, screenshots, Google Search, Fast Search, and account usage.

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

`SearchGoogleAsync(GoogleSearchRequest)` and `FastSearchAsync(FastSearchRequest)` return the provider's `JObject`, preserving the different result shapes. `GetUsageAsync()` returns credit and concurrency usage. `AdditionalParameters` on scrape and Google requests supports other provider query parameters.

Authentication uses a bearer header. Each operation makes one attempt; callers supply retry policies. `ScrapingBeeException` extends `Universal.Common.Net.Http.HttpException` and preserves the status, response body in `Content`, and response/content headers in `Headers`. With `TransparentStatusCode = true`, unsuccessful target statuses also throw. Hosts control how failure details are recorded or exposed.

The default client owns its transport and uses a three-minute transport timeout. Injected transports retain their settings and lifetime. All network methods accept cancellation tokens. The client also exposes the standard `HttpServiceClient` pipeline hooks.

Build and test with the .NET 11 SDK:

```shell
dotnet build Universal.ScrapingBee.slnx -c Release
dotnet test Universal.ScrapingBee.slnx --filter TestCategory!=Live
dotnet test Universal.ScrapingBee.slnx --filter TestCategory=Live
```

Live tests use the account key in their source and consume API credits. The suite runs them sequentially. The account usage endpoint permits six calls per minute.
