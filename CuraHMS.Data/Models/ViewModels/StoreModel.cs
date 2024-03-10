using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    
    public class StoreModel
    {
        public long StoreId { get; set; }
        public string StoreName { get; set; }
        public string StoreNo { get; set; }

        public long? StockId { get; set; }
        public long? PurchaseOrderItemId { get; set; }
        public long ProductInformationId { get; set; }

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
        public long? SupplyInformationId { get; set; }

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
    }
}
