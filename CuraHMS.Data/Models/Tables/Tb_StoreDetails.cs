using System;
using System.Collections.Generic;
using System.Text;


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CuraHMS.Data.Models.Tables
{


    public class Tb_StoreDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long StoreId { get; set; }
        public string StoreName { get; set; }
        public string StoreNo { get; set; }


        [ForeignKey("StockId")]
        public long? StockId { get; set; }
        public Tb_StockDetails Tb_StockDetails { get; set; }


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
        public int SaleUnit { get; set; }
        public decimal? PurchasePrice { get; set; }
        public int PurchaseUnit { get; set; }
        public string GRNNumber { get; set; }
        public string LastSupplier { get; set; }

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
        public string StoreType { get; set; }

        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string LastModifiedBy { get; set; }
        public int TransferQuantity { get; set; }
        public int DepartmentId { get; set; }
        public int DepartmentStoreId { get; set; }
        public int? StorePositionId { get; set; }
        public int? WastageQty { get; set; }
        public string ReasonOfWastage { get; set; }

    }
    public class Tb_DepartmentStoreDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long StoreId { get; set; }
        public string StoreName { get; set; }
        public string StoreNo { get; set; }


        //[ForeignKey("StockId")]
        public long? StockId { get; set; }
        //public Tb_StockDetails Tb_StockDetails { get; set; }


        //[ForeignKey("PurchaseOrderItemId")]
        public long? PurchaseOrderItemId { get; set; }
       // public Tb_PurchaseOrderItemDetails Tb_PurchaseOrderItemDetails { get; set; }

       // [ForeignKey("ProductInformationId")]
        public long ProductInformationId { get; set; }
       public Tb_ProductInformation Tb_ProductInformation { get; set; }

        public string BatchDes { get; set; }
        public bool? IsMultiBatch { get; set; }
        public int BatchStock { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? MRP { get; set; }
        public int SaleUnit { get; set; }
        public decimal? PurchasePrice { get; set; }
        public int PurchaseUnit { get; set; }
        public string GRNNumber { get; set; }
        public string LastSupplier { get; set; }

        //[ForeignKey("SupplyInformationId")]
        public long? SupplyInformationId { get; set; }
        //public Tb_SupplyInformation Tb_SupplyInformation { get; set; }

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
        public string StoreType { get; set; }

        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string LastModifiedBy { get; set; }
        public int TransferQuantity { get; set; }
        public int DepartmentId { get; set; }
        public int DepartmentStoreId { get; set; }
        public int? StorePositionId { get; set; }
        public int? WastageQty { get; set; }
        public string ReasonOfWastage { get; set; }

    }
}
