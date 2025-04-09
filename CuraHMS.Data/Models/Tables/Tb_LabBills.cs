using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_LabBills
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long LabBillId { get; set; }
        public string BillNumber { get; set; }
        public DateTime BillDate { get; set; }
        [ForeignKey("Tb_PatientRegistration")]
        public long PatientRegistrationId { get; set; }
        public long UserId { get; set; }
        public int? ReturnUserId { get; set; }
        public DateTime? ReturnDatetime { get; set; }
        public double? DueAmount { get; set; }
        public DateTime? ReceivedDueDate { get; set; }
        public int? DepartmentId { get; set; }
        public int? DoctorId { get; set; }
        [ForeignKey("Tb_HospitalVisit")]
        public long? HospitalVisitId { get; set; }
        public double TotalAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double ReturnAmount { get; set; }
        public long? EditedUserId { get; set; }
        [ForeignKey("Tb_InvestigationData")]
        public int? InvestigationListId { get; set; }
        public int? LabInvestigationId { get; set; }
        public string ReportStatus { get; set; }
        public bool IsAdvancePayment { get; set; }
        public double GrandTotal { get; set; }
        public string cardNo { get; set; }
        public long? SettledBy { get; set; }
        public List<Tb_LabBillItem> Tb_LabBillItem { get; set; }
        public virtual Tb_HospitalVisit Tb_HospitalVisit { get; set; }
        public virtual Tb_PatientRegistration Tb_PatientRegistration { get; set; }

        public virtual Tb_InvestigationData Tb_InvestigationData { get; set; }
        public string PaymentMode { get; set; }
    }


}
