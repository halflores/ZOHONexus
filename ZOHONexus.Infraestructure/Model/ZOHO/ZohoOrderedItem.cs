using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.ZOHO
{
    public class ZohoOrderedItem
    {
        [JsonProperty("id")]
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonProperty("Description")]
        [JsonPropertyName("Description")]
        public string? Description { get; set; }

        [JsonProperty("Discount")]
        [JsonPropertyName("Discount")]
        public decimal Discount { get; set; }

        [JsonProperty("Created_Time")]
        [JsonPropertyName("Created_Time")]
        public DateTime? CreatedTime { get; set; }

        [JsonProperty("Parent_Id")]
        [JsonPropertyName("Parent_Id")]
        public ZohoParentReference? ParentId { get; set; }

        [JsonProperty("SAP_UomCode")]
        [JsonPropertyName("SAP_UomCode")]
        public string? SAP_UomCode { get; set; }

        [JsonProperty("SAP_UomEntry")]
        [JsonPropertyName("SAP_UomEntry")]
        public string? SAP_UomEntry { get; set; }

        [JsonProperty("SAP_UomName")]
        [JsonPropertyName("SAP_UomName")]
        public string? SAP_UomName { get; set; }

        [JsonProperty("Sequence_Number")]
        [JsonPropertyName("Sequence_Number")]
        public string? SequenceNumber { get; set; }

        [JsonProperty("Product_Name")]
        [JsonPropertyName("Product_Name")]
        public ZohoProductReference? ProductName { get; set; }

        [JsonProperty("Quantity")]
        [JsonPropertyName("Quantity")]
        public decimal Quantity { get; set; }

        [JsonProperty("Tax")]
        [JsonPropertyName("Tax")]
        public decimal Tax { get; set; }

        [JsonProperty("Net_Total")]
        [JsonPropertyName("Net_Total")]
        public decimal NetTotal { get; set; }

        [JsonProperty("Total")]
        [JsonPropertyName("Total")]
        public decimal Total { get; set; }

        [JsonProperty("Line_Tax")]
        [JsonPropertyName("Line_Tax")]
        public List<ZohoLineTax> LineTax { get; set; } = new();

        [JsonProperty("Price_Book_Name")]
        [JsonPropertyName("Price_Book_Name")]
        public string? PriceBookName { get; set; }

        [JsonProperty("List_Price")]
        [JsonPropertyName("List_Price")]
        public decimal ListPrice { get; set; }

        [JsonProperty("Total_After_Discount")]
        [JsonPropertyName("Total_After_Discount")]
        public decimal TotalAfterDiscount { get; set; }

        [JsonProperty("Quantity_Shipped")]
        [JsonPropertyName("Quantity_Shipped")]
        public decimal? QuantityShipped { get; set; }

        [JsonProperty("Quantity_In_Stock")]
        [JsonPropertyName("Quantity_In_Stock")]
        public decimal? QuantityInStock { get; set; }
    }
}
