using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.ZOHO
{
    public class ZohoWebhookData
    {
        public string? operation { get; set; }
        public List<ZohoWebhookRecord>? data { get; set; }
    }
}
