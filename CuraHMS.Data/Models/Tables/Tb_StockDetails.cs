using System;
using System.Collections.Generic;
using System.Text;



using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_StockDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long StockId { get; set; }

        [ForeignKey("PurchaseOrderItemId")]
        public long? PurchaseOrderItemId { get; set; }
        public Tb_PurchaseOrderItemDetails Tb_PurchaseOrderItemDetails { get; set; }

        [ForeignKey("ProductInformationId")]
        public long ProductInformationId { get; set; }
        public Tb_ProductInformation Tb_ProductInformation { get; set; }

        public string BatchDes { get; set; }
        public bool? IsMultiBatch { get; set; }
        public int BatchStock { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? MRP { get; set; }
        public double? SaleUnit { get; set; }
        public decimal? PurchasePrice { get; set; }
        public int PurchaseUnit { get; set; }
        public string GRNNumber { get; set; }
        public string LastSupplier { get; set; }
        public int? StockPositionId { get; set; }

        [ForeignKey("SupplyInformationId")]
        public long? SupplyInformationId { get; set; }
        public Tb_SupplyInformation Tb_SupplyInformation { get; set; }

        public DateTime? LastReceivedDate { get; set; }
        public DateTime? LastSoldDate { get; set; }
        public string OfferDes { get; set; }
        public decimal? RetailPrice { get; set; }
        public string Tanar { get; set; }
        public decimal? Margin { get; set; }
        public bool? IsLocked { get; set; }
        public decimal? ItemCost { get; set; }
        public string ExciseDuty { get; set; }
        public decimal? MarginOnCost { get; set; }
        public decimal? MarginOnSale { get; set; }
        public decimal? MarginWithoutFreeCost { get; set; }
        public decimal? MarginWithoutFreeOnSale { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string InvoiceNumber { get; set; }
        public string Offer { get; set; }
        public string UOM { get; set; }
        public string BatchLock { get; set; }
        public decimal? GST { get; set; }
        public decimal? SGST { get; set; }
        public decimal? CGST { get; set; }
        public int? CreatedBy { get; set; }
        public int? WastageQty { get; set; }
        public string ReasonOfWastage { get; set; }
    }
}
