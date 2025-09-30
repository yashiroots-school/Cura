using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

//using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class DepartmentPurchaseOrderModel
    {

        public DepartmentPurchaseOrderModel()
        {
            DepartmentPurchaseOrderItem = new List<DepartmentPurchaseOrderItem>();
        }
        //[Key]
        public long PurchaseOrderId { get; set; }
        public long ParentPurchaseOrderId { get; set; }
        public string PONo { get; set; }
        public DateTime PODate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public long SupplyInformationId { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string BillNo { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public double? GSTAmount { get; set; }
        public double? SGST { get; set; }
        public double? CGST { get; set; }
        public decimal GrandTotal { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public string Address { get; set; }
        public string Telephone { get; set; }
        public string GSTNumber { get; set; }
        public string AadharNumber { get; set; }
        public long DepartmentId { get; set; }
        [Display(Name = "Department")]
        public string DepartmentName { get; set; }


        public List<DepartmentPurchaseOrderItem> DepartmentPurchaseOrderItem { get; set; }
        public Tb_SupplyInformation SupplyInformation { get; set; }
    }

    public class DepartmentPurchaseOrderItem : DepartmentStockModel
    {
        public long PurchaseOrderItemId { get; set; }
        public long ParentPurchaseOrderId { get; set; }
        public long? PurchaseOrderId { get; set; }
        public long? ProductInformationId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ItemCode { get; set; }
        public int? Quantity { get; set; }
        public int? POQty { get; set; }
        public int? FreeQuantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? Amount { get; set; }
        public double? GST { get; set; }
        public double? SGST { get; set; }
        public double? CGST { get; set; }
        public int ActualQuantity { get; set; }
        public string BatchNo { get; set; }
        public DateTime? Expiry { get; set; }
        public decimal? MRP { get; set; }
        public string ManufactureId { get; set; }
        public int ProductTypeId { get; set; }
        public string ProductTypeName { get; set; }
        public string ManufactureName { get; set; }
        public int? ProductQtyId { get; set; }
        public decimal? VendorPrice { get; set; }
        public string ProductQty { get; set; }
        public List<Tb_ProductBillDataList> Tb_ProductBillDataList{ get; set; }
        public int? WastageQty { get; set; }
        public string ReasonOfWastage { get; set; }
    }
    //public class PharmacyPOPdfModel
    //{
    //    public decimal? TotalAmount { get; set; }
    //    public decimal? DiscountAmount { get; set; }
    //    public double? GSTAmount { get; set; }
    //    public double? CGST { get; set; }
    //    public double? SGST { get; set; }
    //    public decimal? GrandTotal { get; set; }
    //    public string FromDate { get; set; }
    //    public string ToDate { get; set; }
    //    public string ReportType { get; set; }
    //    public List<PurchaseOrderModel> PurchaseOrderModel { get; set; }
    //}
    //public class PurchaseOrderReportModel
    //{
    //    public string PartyName { get; set; }
    //    public string BillNo { get; set; }
    //    public decimal? DiscountAmount { get; set; }
    //    public double? GST { get; set; }
    //    public double? CGST { get; set; }
    //    public double? SGST { get; set; }
    //    public decimal? Gross { get; set; }
    //    public DateTime CreatedDate { get; set; }
    //    public decimal? TotalAmount { get; set; }
    //    public string ReportType { get; set; }
    //    public long purchaseOrderID { get; set; }
    //    public string SupplierName { get; set; }
    //    public string BatchNo { get; set; }
    //    public DateTime? ExpiryDate { get; set; }
        

    //}
    //public class PurchaseItemModel
    //{
    //    public string ProductName { get; set; }
    //    public string SupplierName { get; set; }
    //    public string BatchNo { get; set; }
    //    public double? GST { get; set; }
    //    public double? CGST { get; set; }
    //    public double? SGST { get; set; }
    //    public decimal? Gross { get; set; }
    //    public string ExpiryDate { get; set; }
    //    public decimal? Quantity { get; set; }
    //    public decimal? Amount { get; set; }

    //}

    //public class SupplyInformationModel
    //{
    //    public long SupplyInformationId { get; set; }
    //    public string SupplierName { get; set; }
    //}
    //public class ExpiryReportModel
    //{
    //    public List<PurchaseItemModel> PurchaseItemModel { get; set; }
    //    public List<SupplyInformationModel> SupplyInformationModel { get; set; }
    //    public List<Tb_StoreDataList> tb_StoreDataLists { get; set; }
    //}
}
