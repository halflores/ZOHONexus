using ZOHONexus.Infraestructure.Model.SAP;

namespace Transit.Contracts.Events
{
    public class ItemEvent
    {
        public string EventType { get; set; } = null!;
        public MdoSIXTY_OUTBOX_ITEMS SIXTY_OUTBOX_ITEMS { get; set; } = null!;
        public DateTime Timestamp { get; set; }
        public string Source { get; set; } = null!;
        public Guid CorrelationId { get; set; }
    }
}
