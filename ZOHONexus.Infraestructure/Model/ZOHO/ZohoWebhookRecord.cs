using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.ZOHO
{
    public class ZohoWebhookRecord
    {
        public string? id { get; set; }
        public string? Account_Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? SAP_Business_Partner_Code { get; set; }
        public string? Tax_Number { get; set; }
        public string? Modified_Time { get; set; }
    }
}
