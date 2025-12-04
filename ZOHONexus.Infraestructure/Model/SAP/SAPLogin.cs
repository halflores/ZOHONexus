using Newtonsoft.Json;

namespace ZOHONexus.Infraestructure.Model.SAP
{
    public class SAPLogin
    {
        [JsonProperty(PropertyName = "login")]
        public string? login { get; set; }

        [JsonProperty(PropertyName = "password")]
        public string? password { get; set; }

    }
}
