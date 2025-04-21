using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class LabBillingModel
    {
        public int LabBillId { get; set; }
        public string BillNumber { get; set; }
        public string PatientName { get; set; }
        public string CardNo { get; set; }
        public string Age { get; set; }
        public string Sex { get; set; }
        public string Address { get; set; }
        public DateTime BillDate { get; set; }
        public long PatientRegistrationId { get; set; }
        public long UserId { get; set; }
        public DateTime? ReceivedDueDate { get; set; }
        public long? HospitalVisitId { get; set; }
        public double TotalAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double? DueAmount { get; set; }
        public long? EditedUserId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DoctorId { get; set; }
        public string TestNames { get; set; }
        public string ReportStatus { get; set; }
        public bool IsAdvancePayment { get; set; }
        public double GrandTotal { get; set; }
        public string PaymentMode { get; set; }
        public bool NonHospiatalPatient { get; set; }
        public string PhoneNumber { get; set; }
        public string Doctor { get; set; }
        public string PatientCategory { get; set; }
        public List<LabBillingItemModel> LabBillItems { get; set; }
        public Tb_HospitalVisit Tb_HospitalVisit { get; set; }
        public Tb_PatientRegistration Tb_PatientRegistration { get; set; }
        public Tb_NonHospitalPatient Tb_NonHospitalPatient { get; set; }
        public Tb_LabBills Tb_LabBills { get; set; }
    }
    public class LabBillingItemModel
    {
        public bool? refundItem { get; set; }
        public int LabBillItemId { get; set; }
        public int LabBillId { get; set; }
        public int TestId { get; set; }
        public int TestAmount { get; set; }
        public Nullable<int> Quantity { get; set; }
        public double DiscountAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
