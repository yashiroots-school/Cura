using System;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_DepartmentPurchaseOrderItemDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PurchaseOrderItemId { get; set; }

        //[ForeignKey("PurchaseOrderId")]
        public long? PurchaseOrderId { get; set; }
        public long ParentPurchaseOrderId { get; set; }
        public Tb_DepartmentPurchaseOrderDetails Tb_PurchaseOrderDetails { get; set; }

        //[ForeignKey("ProductInformationId")]
        public long? ProductInformationId { get; set; }
        public Tb_ProductInformation Tb_ProductInformation { get; set; }

        public string ItemCode { get; set; }
        public int? FreeQuantity { get; set; }
        public int? Quantity { get; set; }
        public int? POQty { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? Amount { get; set; }
        public double? GST { get; set; }
        public double? SGST { get; set; }
        public double? CGST { get; set; }
        public int ActualQuantity { get; set; }
        public string ManufactureId { get; set; }
        public string BatchNo { get; set; }
        public DateTime? Expiry { get; set; }
        public decimal? MRP { get; set; }
        public int ProductTypeId { get; set; }
        public int? ProductQtyId { get; set; }

    }
}
