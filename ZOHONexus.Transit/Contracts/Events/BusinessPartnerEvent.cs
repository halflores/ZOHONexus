using ZOHONexus.Infraestructure.Model.SAP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transit.Contracts.Events
{
    public class BusinessPartnerEvent
    {
        public string EventType { get; set; } = null!;
        public MdoBusinessPartners BusinessPartner { get; set; } = null!;
        public DateTime Timestamp { get; set; }
        public string Source { get; set; } = null!;
        public Guid CorrelationId { get; set; }
    }
}
