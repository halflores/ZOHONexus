using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.ZOHO
{
    public class ZohoApproval
    {
        [JsonProperty("delegate")]
        [JsonPropertyName("delegate")]
        public bool Delegate { get; set; }
        public bool takeover { get; set; }
        public bool approve { get; set; }
        public bool reject { get; set; }
        public bool resubmit { get; set; }

    }
}
