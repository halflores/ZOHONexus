using ZOHONexus.Infraestructure.Model.SAP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.Event
{
    public class BusinessPartnerEvent
    {
        public string? EventType { get; set; }
        public MdoBusinessPartners? BusinessPartner { get; set; }
        public DateTime Timestamp { get; set; }
        public string? Source { get; set; }
    }

    public class MassTransitEnvelope<T>
    {
        public string? MessageId { get; set; }
        public string? RequestId { get; set; }
        public string? CorrelationId { get; set; }
        public string? ConversationId { get; set; }
        public string? InitiatorId { get; set; }
        public string? SourceAddress { get; set; }
        public string? DestinationAddress { get; set; }
        public string? ResponseAddress { get; set; }
        public string? FaultAddress { get; set; }
        public string[]? MessageType { get; set; }
        public T? Message { get; set; }
        public DateTime? ExpirationTime { get; set; }
        public DateTime SentTime { get; set; }
        public Dictionary<string, object>? Headers { get; set; }
        public HostInfo? Host { get; set; }
    }

    public class HostInfo
    {
        public string? MachineName { get; set; }
        public string? ProcessName { get; set; }
        public int ProcessId { get; set; }
        public string? Assembly { get; set; }
        public string? AssemblyVersion { get; set; }
        public string? FrameworkVersion { get; set; }
        public string? MassTransitVersion { get; set; }
        public string? OperatingSystemVersion { get; set; }
    }
}