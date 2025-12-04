using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Model.ZOHO
{
    public class ZohoSalesOrder
    {
        [JsonProperty("id")]
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonProperty("Owner")]
        [JsonPropertyName("Owner")]
        public ZohoOwner? Owner { get; set; }

        [JsonProperty("$currency_symbol")]
        [JsonPropertyName("$currency_symbol")]
        public string? CurrencySymbol { get; set; }

        [JsonProperty("SAP_Grupo")]
        [JsonPropertyName("SAP_Grupo")]
        public string? SAP_Grupo { get; set; }

        [JsonProperty("Tax")]
        [JsonPropertyName("Tax")]
        public decimal Tax { get; set; }

        [JsonProperty("Last_Activity_Time")]
        [JsonPropertyName("Last_Activity_Time")]
        public string? LastActivityTime { get; set; }

        [JsonProperty("Deal_Name")]
        [JsonPropertyName("Deal_Name")]
        public ZohoDealReference? DealName { get; set; }

        [JsonProperty("Billing_Country")]
        [JsonPropertyName("Billing_Country")]
        public string? BillingCountry { get; set; }

        [JsonProperty("Account_Name")]
        [JsonPropertyName("Account_Name")]
        public ZohoAccountReference? AccountName { get; set; }

        [JsonProperty("Carrier")]
        [JsonPropertyName("Carrier")]
        public string? Carrier { get; set; }

        [JsonProperty("Status")]
        [JsonPropertyName("Status")]
        public string? Status { get; set; }

        [JsonProperty("Sales_Commission")]
        [JsonPropertyName("Sales_Commission")]
        public string? SalesCommission { get; set; }

        [JsonProperty("Grand_Total")]
        [JsonPropertyName("Grand_Total")]
        public decimal GrandTotal { get; set; }

        [JsonProperty("Ordered_Items")]
        [JsonPropertyName("Ordered_Items")]
        public List<ZohoOrderedItem> OrderedItems { get; set; } = new();

        [JsonProperty("Due_Date")]
        [JsonPropertyName("Due_Date")]
        public DateTime? DueDate { get; set; }

        [JsonProperty("Quote_Name")]
        [JsonPropertyName("Quote_Name")]
        public ZohoQuotedReference? QuoteName { get; set; }

        [JsonProperty("Pending")]
        [JsonPropertyName("Pending")]
        public string? Pending { get; set; }

        [JsonProperty("Billing_Street")]
        [JsonPropertyName("Billing_Street")]
        public string? BillingStreet { get; set; }

        [JsonProperty("Adjustment")]
        [JsonPropertyName("Adjustment")]
        public decimal Adjustment { get; set; }

        [JsonProperty("Created_Time")]
        [JsonPropertyName("Created_Time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("SAP_Monto_Disponible")]
        [JsonPropertyName("SAP_Monto_Disponible")]
        public decimal SAP_Monto_Disponible { get; set; }

        [JsonProperty("Terms_and_Conditions")]
        [JsonPropertyName("Terms_and_Conditions")]
        public string? TermsAndConditions { get; set; }

        [JsonProperty("Sub_Total")]
        [JsonPropertyName("Sub_Total")]
        public decimal SubTotal { get; set; }

        [JsonProperty("Billing_Code")]
        [JsonPropertyName("Billing_Code")]
        public string? BillingCode { get; set; }

        [JsonProperty("SAP_Business_Partner_Code")]
        [JsonPropertyName("SAP_Business_Partner_Code")]
        public string? SAP_Business_Partner_Code { get; set; }

        [JsonProperty("Purchase_Order")]
        [JsonPropertyName("Purchase_Order")]
        public string? PurchaseOrder { get; set; }

        [JsonProperty("Excise_Duty")]
        [JsonPropertyName("Excise_Duty")]
        public string? ExciseDuty { get; set; }

        [JsonProperty("Shipping_City")]
        [JsonPropertyName("Shipping_City")]
        public string? ShippingCity { get; set; }

        [JsonProperty("Shipping_Country")]
        [JsonPropertyName("Shipping_Country")]
        public string? ShippingCountry { get; set; }

        [JsonProperty("Shipping_Code")]
        [JsonPropertyName("Shipping_Code")]
        public string? ShippingCode { get; set; }

        [JsonProperty("Billing_City")]
        [JsonPropertyName("Billing_City")]
        public string? BillingCity { get; set; }

        [JsonProperty("SO_Number")]
        [JsonPropertyName("SO_Number")]
        public string? SoNumber { get; set; }

        [JsonProperty("Created_By")]
        [JsonPropertyName("Created_By")]
        public ZohoUser? CreatedBy { get; set; }

        [JsonProperty("Shipping_Street")]
        [JsonPropertyName("Shipping_Street")]
        public string? ShippingStreet { get; set; }

        [JsonProperty("SAP_Nro_Documento")]
        [JsonPropertyName("SAP_Nro_Documento")]
        public string? SAP_Nro_Documento { get; set; }

        [JsonProperty("Description")]
        [JsonPropertyName("Description")]
        public string? Description { get; set; }

        [JsonProperty("Discount")]
        [JsonPropertyName("Discount")]
        public decimal Discount { get; set; }

        [JsonProperty("SAP_Tipo_Documento")]
        [JsonPropertyName("SAP_Tipo_Documento")]
        public string? SAP_Tipo_Documento { get; set; }

        [JsonProperty("Shipping_State")]
        [JsonPropertyName("Shipping_State")]
        public string? ShippingState { get; set; }

        [JsonProperty("Modified_By")]
        [JsonPropertyName("Modified_By")]
        public ZohoUser? ModifiedBy { get; set; }

        [JsonProperty("SAP_Deuda_Vencida")]
        [JsonPropertyName("SAP_Deuda_Vencida")]
        public string? SAP_Deuda_Vencida { get; set; }

        [JsonProperty("SAP_WhsCode")]
        [JsonPropertyName("SAP_WhsCode")]
        public string? SAP_WhsCode { get; set; }

        [JsonProperty("Modified_Time")]
        [JsonPropertyName("Modified_Time")]
        public DateTime? ModifiedTime { get; set; }

        [JsonProperty("Subject")]
        [JsonPropertyName("Subject")]
        public string? Subject { get; set; }

        [JsonProperty("Contact_Name")]
        [JsonPropertyName("Contact_Name")]
        public ZohoContactReference? ContactName { get; set; }

        [JsonProperty("SAP_Fecha_Limite")]
        [JsonPropertyName("SAP_Fecha_Limite")]
        public DateOnly? SAP_Fecha_Limite { get; set; }

        [JsonProperty("Billing_State")]
        [JsonPropertyName("Billing_State")]
        public string? BillingState { get; set; }

        [JsonProperty("Tag")]
        [JsonPropertyName("Tag")]
        public List<string> Tag { get; set; } = new();

        [JsonProperty("Customer_No")]
        [JsonPropertyName("Customer_No")]
        public string? CustomerNo { get; set; }

        [JsonProperty("SAP_Response")]
        [JsonPropertyName("SAP_Response")]
        public string? SAP_Response { get; set; }

        [JsonProperty("SAP_DocEntry")]
        [JsonPropertyName("SAP_DocEntry")]
        public string? SAP_DocEntry { get; set; }
    }
}
