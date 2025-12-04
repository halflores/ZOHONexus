using ZOHONexus.Infraestructure.Model.ZOHO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Repository.Interfaz
{
    public interface IAccountHandler
    {
        Task<ZohoAccount> GetAccountAsync(string accountId);
        Task<List<ZohoAccount>> GetAllAccountAsync();
        Task<string> CreateAccountAsync(ZohoAccount account);
        Task<string> UpdateAccountAsync(string accountId, ZohoAccount account);
        Task<ZohoAccount> GetAccountByBusinessPartnerCodeAsync(string businessPartnerCode);

    }
}
