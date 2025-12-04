using ZOHONexus.Infraestructure.Model.ZOHO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Repository.Interfaz
{
    public interface ISalesOrderHandler
    {
        Task<ZohoSalesOrder> GetSalesOrderAsync(string orderId);
        Task<ZohoSalesOrder> GetSalesOrderByQuoteNumberAsync(string quoteNumber);
        Task<string> UpdateSalesOrderAsync(string salesOrderId, ZohoSalesOrder salesOrder);
    }

}