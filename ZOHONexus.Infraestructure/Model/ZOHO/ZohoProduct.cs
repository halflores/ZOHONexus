using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.ZOHO
{
    public class ZohoProduct
    {
        [JsonProperty("id")]
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonProperty("Product_Name")]
        [JsonPropertyName("Product_Name")]
        [Required(ErrorMessage = "El nombre del producto es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string ProductName { get; set; } = string.Empty;

        [JsonProperty("Product_Code")]
        [JsonPropertyName("Product_Code")]
        [StringLength(50, ErrorMessage = "El código no puede exceder los 50 caracteres")]
        public string? ProductCode { get; set; }

        [JsonProperty("Product_Category")]
        [JsonPropertyName("Product_Category")]
        public string? ProductCategory { get; set; }

        [JsonProperty("Manufacturer")]
        [JsonPropertyName("Manufacturer")]
        public string? Manufacturer { get; set; }

        [JsonProperty("Vendor_Name")]
        [JsonPropertyName("Vendor_Name")]
        public string? VendorName { get; set; }

        [JsonProperty("Sales_Start_Date")]
        [JsonPropertyName("Sales_Start_Date")]
        public DateTime? SalesStartDate { get; set; }

        [JsonProperty("Sales_End_Date")]
        [JsonPropertyName("Sales_End_Date")]
        public DateTime? SalesEndDate { get; set; }

        [JsonProperty("Support_Start_Date")]
        [JsonPropertyName("Support_Start_Date")]
        public DateTime? SupportStartDate { get; set; }

        [JsonProperty("Support_Expiry_Date")]
        [JsonPropertyName("Support_Expiry_Date")]
        public DateTime? SupportExpiryDate { get; set; }

        [JsonProperty("Unit_Price")]
        [JsonPropertyName("Unit_Price")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser mayor o igual a 0")]
        public decimal? UnitPrice { get; set; }

        [JsonProperty("Tax")]
        [JsonPropertyName("Tax")]
        public List<string>? Tax { get; set; }

        [JsonProperty("Taxable")]
        [JsonPropertyName("Taxable")]
        public bool? Taxable { get; set; }

        [JsonProperty("Commission_Rate")]
        [JsonPropertyName("Commission_Rate")]
        [Range(0, 100, ErrorMessage = "La comisión debe estar entre 0 y 100")]
        public decimal? CommissionRate { get; set; }

        [JsonProperty("Description")]
        [JsonPropertyName("Description")]
        [StringLength(2000, ErrorMessage = "La descripción no puede exceder los 2000 caracteres")]
        public string? Description { get; set; }

        [JsonProperty("Product_Active")]
        [JsonPropertyName("Product_Active")]
        public bool? ProductActive { get; set; } = true;

        [JsonProperty("Qty_in_Stock")]
        [JsonPropertyName("Qty_in_Stock")]
        [Range(0, int.MaxValue, ErrorMessage = "La cantidad en stock debe ser mayor o igual a 0")]
        public int? QtyInStock { get; set; }

        [JsonProperty("Handler")]
        [JsonPropertyName("Handler")]
        public string? Handler { get; set; }

        [JsonProperty("Qty_Ordered")]
        [JsonPropertyName("Qty_Ordered")]
        public int? QtyOrdered { get; set; }

        [JsonProperty("Qty_in_Demand")]
        [JsonPropertyName("Qty_in_Demand")]
        public int? QtyInDemand { get; set; }

        [JsonProperty("Owner")]
        [JsonPropertyName("Owner")]
        public ZohoOwner? Owner { get; set; }

        [JsonProperty("Created_By")]
        [JsonPropertyName("Created_By")]
        public ZohoCreatedBy? CreatedBy { get; set; }

        [JsonProperty("Modified_By")]
        [JsonPropertyName("Modified_By")]
        public ZohoModifiedBy? ModifiedBy { get; set; }

        [JsonProperty("Created_Time")]
        [JsonPropertyName("Created_Time")]
        public DateTime? CreatedTime { get; set; }

        [JsonProperty("Modified_Time")]
        [JsonPropertyName("Modified_Time")]
        public DateTime? ModifiedTime { get; set; }

        [JsonProperty("Tag")]
        [JsonPropertyName("Tag")]
        public List<string>? Tags { get; set; }

        // Propiedades adicionales personalizadas
        [JsonProperty("Usage_Unit")]
        [JsonPropertyName("Usage_Unit")]
        public string? UsageUnit { get; set; }

        [JsonProperty("Qty_per_Unit")]
        [JsonPropertyName("Qty_per_Unit")]
        public decimal? QtyPerUnit { get; set; }

        [JsonProperty("Reorder_Level")]
        [JsonPropertyName("Reorder_Level")]
        public int? ReorderLevel { get; set; }

        public string? SAP_UomCode { get; set; }

        //// Constructor
        //public ZohoProduct()
        //{
        //    Tags = new List<string>();
        //    ProductActive = true;
        //}

        //// Métodos de utilidad
        //public bool IsActive => ProductActive ?? false;

        //public bool IsInStock => (QtyInStock ?? 0) > 0;

        //public bool NeedsReorder => (QtyInStock ?? 0) <= (ReorderLevel ?? 0);

        //public decimal GetTotalValue()
        //{
        //    return (QtyInStock ?? 0) * (UnitPrice ?? 0);
        //}

        //public override string ToString()
        //{
        //    return $"{ProductName} ({ProductCode}) - {UnitPrice:C}";
        //}
    }
}
