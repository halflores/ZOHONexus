using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.SAP
{
    public class MdoSIXTY_OUTBOX_ITEMS
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? U_ItemCode { get; set; }
        public string? U_ItemName { get; set; }
        public string? U_SalesUnit { get; set; }
        public DateTime U_CreatedAt { get; set; }
        public string U_IsProcessed { get; set; } = null!;
        public DateTime U_TreatedDateTime { get; set; }
        public DateTime U_ProcessedAtHour { get; set; }
        public string? U_EventType { get; set; } // 'CREATE' or 'UPDATE'
        public string? U_ErrorMessage { get; set; }
        public int U_RetryCount { get; set; }
    }
}
