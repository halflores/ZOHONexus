using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace ZOHONexus.Infraestructure.Model.ZOHO
{
    public class ZohoContacts
    {
        public string id { get; set; } = null!;
        public string? First_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Full_Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? Department { get; set; }
        public DateTime Last_Activity_Time { get; set; }
        public ZohoOwner? Owner { get; set; }

        [JsonProperty("$approval")]
        [JsonPropertyName("$approval")]
        public ZohoApproval? Approval { get; set; }

        [JsonProperty("Created_By")]
        [JsonPropertyName("Created_By")]
        public ZohoCreatedBy? Created_By { get; set; }

        // Campos personalizados
        public string? SAP_Business_Partner_Code { get; set; } // Campo personalizado
    }
}
