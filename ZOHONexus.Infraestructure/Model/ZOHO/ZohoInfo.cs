using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.ZOHO
{
    public class ZohoInfo
    {
        [JsonProperty("count")]
        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonProperty("page")]
        [JsonPropertyName("page")]
        public int Page { get; set; }

        [JsonProperty("per_page")]
        [JsonPropertyName("per_page")]
        public int PerPage { get; set; }

        [JsonProperty("more_records")]
        [JsonPropertyName("more_records")]
        public bool MoreRecords { get; set; }
    }
}
