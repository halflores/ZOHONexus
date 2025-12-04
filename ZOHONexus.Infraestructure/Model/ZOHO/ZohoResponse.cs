using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.ZOHO
{
    public class ZohoResponse<T>
    {
        [JsonProperty("data")]
        [JsonPropertyName("data")]
        public List<T> Data { get; set; } = new List<T>();

        [JsonProperty("info")]
        [JsonPropertyName("info")]
        public ZohoInfo Info { get; set; } = new ZohoInfo();
    }
}
