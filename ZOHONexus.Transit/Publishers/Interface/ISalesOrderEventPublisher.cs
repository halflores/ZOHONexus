using ZOHONexus.Infraestructure.Model.ZOHO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Transit.Publishers.Interface
{
    public interface ISalesOrderEventPublisher
    {
        Task PublishSalesOrderCreatedAsync(ZohoSalesOrder payload, int empID);
    }
}
