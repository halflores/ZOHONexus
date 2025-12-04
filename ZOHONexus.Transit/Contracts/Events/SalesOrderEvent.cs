using ZOHONexus.Infraestructure.Model.SAP;

namespace Transit.Contracts.Events
{
    public class SalesOrderEvent
    {
        public string EventType { get; set; } = null!;
        public MdoDocument Document { get; set; } = null!;
        public DateTime Timestamp { get; set; }
        public string Source { get; set; } = null!;
        public Guid CorrelationId { get; set; }
    }
}
