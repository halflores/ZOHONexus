using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.SAP
{
    public class MdoBusinessPartners
    {
        public string CardType { get; set; } = "cCustomer";
        public string? CardCode { get; set; }
        public string? CardName { get; set; }
        public string? CardForeignName { get; set; }
        public int? GroupCode { get; set; }
        public int? Series { get; set; }
        public string Currency { get; set; } = "BS";
        public string? FederalTaxID { get; set; }
        public string? Cellular { get; set; }
        public string? EmailAddress { get; set; }
        public int? Territory { get; set; }
        public string? ContactPerson { get; set; }
        public int? SalesPersonCode { get; set; }
        public string SubjectToWithholdingTax { get; set; } = "boYES";
        public string Frozen { get; set; } = "tYES";
        public string FrozenRemarks { get; set; } = string.Empty;
        public string WTCode { get; set; } = "IT";
        public int? U_Tipo_Documento { get; set; }
        public string? U_COMPLEFE { get; set; }
        public string? U_TIPDOC { get; set; }
        public string? U_ZOHO_ID { get; set; }

        public MdoEmpleado? Empleado { get; set; }
        public MdoTipoDocumento? TipoDocumento { get; set; }
        public List<MdoContactEmployee>? ContactEmployees { get; set; }
        public List<MdoBPAddress>? BPAddresses { get; set; }
    }
}
