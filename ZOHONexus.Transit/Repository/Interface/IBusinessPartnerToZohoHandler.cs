using ZOHONexus.Infraestructure.Model.SAP;
using ZOHONexus.Infraestructure.Model.ZOHO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Transit.Repository.Interface
{
    public interface IBusinessPartnerToZohoHandler
    {
        Task<string> CreateBusinessPartnerAsync(MdoBusinessPartners businessPartner);
        Task<bool> UpdateBusinessPartnerAsync(string accountId, MdoBusinessPartners businessPartner);
        Task<ZohoAccount> BusinessPartnerExistsAsync(string bpCardCode);
        Task<bool> UpdateZohoAccountWithSapCardCodeAsync(ZohoAccount account, string cardCode);
        Task<ZohoAccount> GetAccountAsync(string accountId);
    }
}
