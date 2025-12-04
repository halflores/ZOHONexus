using ZOHONexus.Infraestructure.Model.ZOHO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Repository.Interfaz
{
    public interface IQuotedHandler
    {
        Task<ZohoQuotes> GetQuotedAsync(string quotedId);
        Task<ZohoQuotes> GetQuotedByQuoteNumberAsync(string quoteNumber);
    }
}
