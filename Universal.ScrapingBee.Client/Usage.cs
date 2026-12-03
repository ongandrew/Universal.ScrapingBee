using System;
using Newtonsoft.Json;

namespace Universal.ScrapingBee.Client
{
    /// <summary>Current account credit and concurrency usage.</summary>
    public class Usage
    {
        /// <summary>Credit allowance.</summary>
        [JsonProperty("max_api_credit")]
        public long MaxApiCredit { get; set; }

        /// <summary>Credits consumed.</summary>
        [JsonProperty("used_api_credit")]
        public long UsedApiCredit { get; set; }

        /// <summary>Maximum concurrent requests.</summary>
        [JsonProperty("max_concurrency")]
        public int MaxConcurrency { get; set; }

        /// <summary>Currently executing requests.</summary>
        [JsonProperty("current_concurrency")]
        public int CurrentConcurrency { get; set; }

        /// <summary>Subscription renewal timestamp as supplied by the service, which may omit a time-zone offset.</summary>
        [JsonProperty("renewal_subscription_date")]
        public DateTime? RenewalSubscriptionDate { get; set; }
    }
}
