using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class CommonBillModel
    {
        public long SrNo { get; set; }
        public long Id { get; set; }
        public long PaitentId { get; set; }
        public string Name { get; set; }
        public string BillNo { get; set; }
        public string BillDate { get; set; }
        public double TotalAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double  DueAmount { get; set; }
        public DateTime? dtBillDate { get; set; }
        public int TotalRowCount { get; set; }
        public string CardNo { get; set; }
        //public List<CuraHMS.Data.Models.ViewModels.CommonBillingModels.PharmacySaleDetails> PharmacySaleDetails { get; set; }
        //public List<ViewModels.CommonBillingModels.LabBills> LabBills { get; set; }
        //public List<ViewModels.CommonBillingModels.EchoBill> EchoBill { get; set; }
        //public List<Tb_XrayBill> Tb_XrayBill { get; set; }
        //public List<Tb_SonographyBill> Tb_SonographyBill { get; set; }
        //public List<Tb_InPatientBilling> Tb_InPatientBilling { get; set; }
        //public List<Tb_AmbulanceBill> Tb_AmbulanceBill { get; set; }
    }

    public class CommonBillListModel
    {
        public int SrNo { get; set; }
        public long PaitentId { get; set; }
        public string Name { get; set; }
        public string CardNo { get; set; }
        public string ContactNumber { get; set; }
        public DateTime? lastBillDate { get; set; }
        public int TotalRowCount { get; set; }
        public string PatientType { get; set; }
        public string lastBillDatestring
        {
            get
            {
                return lastBillDate.HasValue ? lastBillDate.GetValueOrDefault().ToString("dd/MM/yyyy") : "";
            }
        }
    }
}
