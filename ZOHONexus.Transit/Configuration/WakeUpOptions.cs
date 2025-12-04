using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Transit.Configuration
{
    public class WakeUpOptions
    {
        public string ElevenCoreBaseUrl { get; set; } = "https://acec.maestro.com.bo";
        public int TimeoutMs { get; set; } = 30000; // 30 segundos
        public int MaxRetries { get; set; } = 3;
        public int RetryDelayMs { get; set; } = 1000; // 1 segundo base
        public int ReadinessMaxRetries { get; set; } = 10;
        public int ReadinessCheckIntervalMs { get; set; } = 2000; // 2 segundos
    }
}
