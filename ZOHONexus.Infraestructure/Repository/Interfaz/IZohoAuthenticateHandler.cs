using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Repository.Interfaz
{
    public interface IZohoAuthenticateHandler
    {
        Task<string> GetAccessTokenAsync();
    }
}
