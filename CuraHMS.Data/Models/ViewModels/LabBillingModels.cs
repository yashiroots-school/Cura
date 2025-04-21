using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class LabBillingModels
    {
        public int Id{ get; set; }
        public string Name { get; set; }
        public string Amount { get; set; }
        public long LabBillItemId { get; set; }
        public long LabBillId { get; set; }
        public string BillNo { get; set; }
        public Double TestAmount { get; set; }
        public Nullable<int> Quantity { get; set; }
        public double DiscountAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
    }

    public class EditLabBillViewModel
        {
        public Tb_LabBills LabBillData { get; set; }
        public PatientInfo PatientData { get; set; }
            public List<LabBillingItemViewModel> LabItemsData { get; set; }
            public decimal? Advance { get; set; }
            public string DoctorName { get; set; }
            public string DeptName { get; set; }
            public List<InvestigationTestViewModel> Tests { get; set; }
        }
    
    public class PatientInfo
        {
            public long PatientRegistrationId { get; set; }
            public string Title { get; set; }
            public string CardNo { get; set; }
            public string Name { get; set; }
            public string Surname { get; set; }
            public string Age { get; set; }
            public string ContactNumber { get; set; }
            public string Sex { get; set; }
            public string Address { get; set; }
            public string PatientType { get; set; }
            public string PatientCategory { get; set; }
            public string CompanyName { get; set; }
            public string Institution { get; set; }
            public string PolicyNumber { get; set; }
            public decimal? AdvanceAmount { get; set; }
        }
    
    public class LabBillingItemViewModel
        {
            public bool? refundItem { get; set; }
            public int Id { get; set; }
            public string Name { get; set; }
            public string Amount { get; set; }
            public int LabBillItemId { get; set; }
            public long LabBillId { get; set; }
            public double? DueAmount { get; set; }
            public double? ReceivedAmount { get; set; }
            public double? DiscountAmount { get; set; }
            public int? Quantity { get; set; } // Only for LabLabBillItem
        }
    
    public class InvestigationTestViewModel
        {
            public int InvestigationListId { get; set; }
            public string InvestigationListName { get; set; }
        }
    
}
