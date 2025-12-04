using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transit.Contracts.Events
{
    public class BusinessPartnerSyncData
    {
        public string? SapCardCode { get; set; }
        public string? ZohoAccountId { get; set; }
        public string? U_ZOHO_ID { get; set; }
        public bool IsSuccessful { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
