using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Transit.Repository.Interface
{
    public interface IWakeUpService
    {
        Task<bool> WakeUpElevenCoreAsync(CancellationToken cancellationToken = default);
        Task<bool> EnsureElevenCoreReadyAsync(CancellationToken cancellationToken = default);
    }
}
