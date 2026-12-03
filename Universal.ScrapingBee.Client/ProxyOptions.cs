using System;

namespace Universal.ScrapingBee.Client
{
    /// <summary>ScrapingBee proxy endpoint and API options encoded in the proxy password.</summary>
    public class ProxyOptions
    {
        /// <summary>The documented HTTP proxy endpoint.</summary>
        public static Uri HttpEndpoint { get; } = new Uri("http://proxy.scrapingbee.com:8886");

        /// <summary>The documented HTTPS proxy endpoint.</summary>
        public static Uri HttpsEndpoint { get; } = new Uri("https://proxy.scrapingbee.com:8887");

        /// <summary>The documented SOCKS5 proxy endpoint. Transport support depends on the consuming runtime.</summary>
        public static Uri Socks5Endpoint { get; } = new Uri("socks5://socks.scrapingbee.com:8888");

        /// <summary>Proxy endpoint. Defaults to the HTTP proxy.</summary>
        public Uri Endpoint { get; set; } = HttpEndpoint;

        /// <summary>Scraping options encoded in the proxy password. Service defaults apply when empty.</summary>
        public ScrapeOptions Parameters { get; set; } = new ScrapeOptions();
    }
}
