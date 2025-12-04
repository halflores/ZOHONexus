using ZOHONexus.Infraestructure.Model.SAP;
using ZOHONexus.Infraestructure.Model.ZOHO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Transit.Publishers.Interface
{
    public interface IAccountEventPublisher
    {
        Task PublishAccountCreatedAsync(ZohoAccount payload, int empID);
        Task PublishAccountUpdatedAsync(ZohoAccount payload);
    }

}
