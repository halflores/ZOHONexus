using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.ZOHO
{
    public class ZohoAccount
    {
        public string id { get; set; } = null!;
        public string? Account_Type { get; set; }
        public string? SIC_Code { get; set; }
        public DateTime? Last_Activity_Time { get; set; }
        public string? Industry { get; set; }
        public string? Account_Site { get; set; }

        [JsonProperty("$state")]
        [JsonPropertyName("$state")]
        public string? State { get; set; }
        public string? Account_Name { get; set; }
        public string? Phone { get; set; }
        //public string? Email { get; set; }
        public string? Website { get; set; }
        public string? Billing_Street { get; set; }
        public string? Billing_City { get; set; }
        public string? Billing_State { get; set; }
        public string? Billing_Code { get; set; }
        public string? Billing_Country { get; set; }
        public string? Shipping_Street { get; set; }
        public string? Shipping_City { get; set; }
        public string? Shipping_State { get; set; }
        public string? Shipping_Code { get; set; }
        public string? Shipping_Country { get; set; }
        public string? Description { get; set; }
        public ZohoOwner? Owner { get; set; }

        [JsonProperty("$approval")]
        [JsonPropertyName("$approval")]
        public ZohoApproval? Approval { get; set; }

        public string? SAP_Business_Partner_Code { get; set; } // Campo personalizado
        public string? SAP_Grupo { get; set; }
        public string? SAP_Nro_Documento { get; set; } = null!; // Campo personalizado
        public string? SAP_Tipo_Documento { get; set; }
    }
}
