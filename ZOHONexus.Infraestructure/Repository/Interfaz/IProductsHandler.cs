using ZOHONexus.Infraestructure.Model.ZOHO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Repository.Interfaz
{
    public interface IProductsHandler
    {
        Task<List<ZohoProduct>> GetAllProductsAsync();
        Task<ZohoProduct> GetProductByIdAsync(string productId);
        Task<string> CreateProductAsync(ZohoProduct product);
        Task<string> UpdateProductAsync(string productId, ZohoProduct product);
        Task<List<ZohoProduct>> SearchProductsAsync(string searchTerm);
        Task<ZohoProduct> GetProductByItemCodeAsync(string itemCode, string salesUnit);
    }
}
