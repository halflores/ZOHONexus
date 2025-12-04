using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Entity
{
    public class ZohoApiOptions
    {
        public string ClientId { get; set; } = null!;
        public string ClientSecret { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public string BaseUrl { get; set; } = null!;
        public string AuthenticationUrl { get; set; } = null!;
        public string Scope { get; set; } = null!;
    }
}
