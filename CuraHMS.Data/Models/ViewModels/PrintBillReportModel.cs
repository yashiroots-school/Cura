using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class PrintBillReportModel
    {
        public long RegId { get; set; }
        public string CardNo { get; set; }
        public string BillNo { get; set; }
        public string PatientName { get; set; }
        public string ContactNumber { get; set; }
        public string DoctorName { get; set; }
        public DateTime PatientRegDate { get; set; }
        public string TotalAmount { get; set; }
        public string ReceivedAmount { get; set; }
        public string DueAmount { get; set; }
        public string ReturnItemTotalAmount { get; set; }
        public string NetPayable { get; set; }
        public string ReturnAmount { get; set; }
        public List<ProductBillModel> ProductBill { get; set; }
        public List<ProductReturnBillModel> ProductReturnBill { get; set; }
        public List<EchoBIllItemModel> EchoBIllItemModel { get; set; }
        public List<LabBillingModels> LabItems { get; set; }
        public List<XrayBillItems> XrayBillItems { get; set; }
        public List<EcgBillItems> EcgBillItems { get; set; }
        public List<Tb_DataListItem> DataListItem { get; set; }
    }
    public class ProductBillModel
    {
        public string ProductName { get; set; }
        public string BillNo { get; set; }
        public string HSNCode { get; set; }
        public string DiscountAmount { get; set; }
        public string Quantity { get; set; }
        public string SalePrice { get; set; }
        public string Amount { get; set; }
        public string ExpiryDate { get; set; }
    }
    public class ProductReturnBillModel
    {
        public string ProductName { get; set; }
        public string BillNo { get; set; }
        public string HNSCode { get; set; }
        public string Quantity { get; set; }
        public string SalePrice { get; set; }
        public string Amount { get; set; }
        public string ReturnItemNo { get; set; }
    }
    public class PatientDeatilsCommonBill
    {
        public long RegId { get; set; }
        public string CardNo { get; set; }
        public string BillNo { get; set; }
        public string PatientName { get; set; }
        public string ContactNumber { get; set; }
        public string DoctorName { get; set; }
        public DateTime PatientRegDate { get; set; }
        public string TotalAmount { get; set; }
        public string ReturnItemTotalAmount { get; set; }
        public string NetPayable { get; set; }
        public List<PrintBillReportModel> PrintBillReportModel { get; set; }
    }
}
