using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transit.Contracts.Events
{
    public class BusinessPartnerConfirmationEvent
    {
        public string? EventType { get; set; } // "BusinessPartnerConfirmed"
        public string? OriginalCorrelationId { get; set; } // ID del evento original
        public string? SourceSystem { get; set; } // "SAP" o "ZOHO"
        public string? TargetSystem { get; set; } // "ZOHO" o "SAP"
        public BusinessPartnerSyncData? SyncData { get; set; }
        public DateTime Timestamp { get; set; }
        public Guid CorrelationId { get; set; }
    }
}
