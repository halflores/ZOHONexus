using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.ZOHO
{
    public class ZohoCreateResult
    {
        public string? code { get; set; }
        public ZohoAccountDetails? details { get; set; }
        public string? message { get; set; }
        public string? status { get; set; }
    }
}
