using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Constants
{
    public static class RequestConstants
    {
        public const string UserAgent = "User-Agent";
        public const string UserAgentValue = "Flurl";
        public const string ContentType = "Content-Type";
        public const string ContentTypeValue = "application/json";
        public const string userHeader = "user-Header";

        public static Dictionary<string, string> Application = new Dictionary<string, string>();
    }
}
