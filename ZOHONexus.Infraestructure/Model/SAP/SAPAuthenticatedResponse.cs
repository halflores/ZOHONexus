using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.SAP
{
    public class SAPAuthenticatedResponse
    {
        [JsonProperty(PropertyName = "Token")]
        public string? Token { get; set; }

        [JsonProperty(PropertyName = "RefreshToken")]
        public string? RefreshToken { get; set; }

        [JsonProperty(PropertyName = "User")]
        public string? User { get; set; }

        [JsonProperty(PropertyName = "Id")]
        public int Id { get; set; }

        [JsonProperty(PropertyName = "Login")]
        public string? Login { get; set; }
    }
}
