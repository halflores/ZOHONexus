using ZOHONexus.Infraestructure.Model.SAP;

namespace Transit.Contracts.Events
{
    public class AccountEvent
    {
        public string EventType { get; set; } = null!;
        public MdoBusinessPartners BusinessPartner { get; set; } = null!;
        public DateTime Timestamp { get; set; }
        public string Source { get; set; } = null!;
        public Guid CorrelationId { get; set; }
    }
}
