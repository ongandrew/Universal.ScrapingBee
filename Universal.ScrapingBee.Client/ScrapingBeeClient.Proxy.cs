using System;
using System.Net;

namespace Universal.ScrapingBee.Client
{
    public partial class ScrapingBeeClient
    {
        /// <summary>Creates proxy configuration using this client's API key. The consumer owns the transport and its certificate validation policy.</summary>
        /// <remarks>HTTPS and SOCKS5 support depend on the consuming runtime. ScrapingBee's proxy intercepts target TLS; configure certificate trust on the consuming transport.</remarks>
        public WebProxy CreateProxy(ProxyOptions options)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ScrapingBeeClient));
            }
            if (options is null)
            {
                throw new ArgumentNullException(nameof(options));
            }
            Uri endpoint = options.Endpoint ?? throw new ArgumentException("A proxy endpoint is required.", nameof(options));
            if (!endpoint.IsAbsoluteUri || (endpoint.Scheme != "http" && endpoint.Scheme != "https" && endpoint.Scheme != "socks5")
                || !string.IsNullOrEmpty(endpoint.UserInfo) || !string.IsNullOrEmpty(endpoint.Query) || !string.IsNullOrEmpty(endpoint.Fragment)
                || endpoint.AbsolutePath != "/")
            {
                throw new ArgumentException("An HTTP, HTTPS, or SOCKS5 proxy endpoint without credentials, a path, query, or fragment is required.", nameof(options));
            }
            if (options.Parameters is null)
            {
                throw new ArgumentException("Proxy parameters are required.", nameof(options));
            }

            string password = SerializeQuery(SerializeParameters(options.Parameters));
            return new WebProxy(endpoint)
            {
                Credentials = new NetworkCredential(_apiKey, password)
            };
        }
    }
}
