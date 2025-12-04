using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Entity
{
    public class ElevenApiOptions
    {
        public string User { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string BaseUrl { get; set; } = null!;
        public int RequestTimeout { get; set; }
    }
}
