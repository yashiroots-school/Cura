using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_InPatientBilling
    {
        [Key]
        public long InvoiceNo { get; set; }

        [ForeignKey("Tb_PatientRegistration")]
        public long PatientRegistrationId { get; set; }

        public string PatientName { get; set; }

        public string CardNo { get; set; }

        public string Age { get; set; }

        public string Sex { get; set; }

        public string Address { get; set; }

        public string Company { get; set; }

        public string Insurance { get; set; }

        public string PolicyNumber { get; set; }

        public DateTime? DischargedOn { get; set; }

        public string BedInfo { get; set; }

        public string AdvanceInfo { get; set; }

        public string DataList { get; set; }

        public decimal? TotalCharges { get; set; }

        public decimal? TotalAdvancePaid { get; set; }

        public decimal? TotalAmountDue { get; set; }

        public string CreatedBy { get; set; }

        public long? CreatedById { get; set; }

        public DateTime? BillDate { get; set; }
        public string PatientType { get; set; }
        public decimal TotalReceiveAmount { get; set; }
        public string paymentMode { get; set; }
        public decimal? ReturnAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public bool IsAdvancedAmountAdjust { get; set; }
        public bool IsDischargedOn { get; set; }
        public bool IsCanceled { get; set; }
        public string CanceledBy { get; set; }
        public DateTime? CanceledDate { get; set; }
        public long HospitalVisitId { get; set; }
        public int DepartmentId { get; set; }
        public int DoctorId { get; set; }
        public long? SettledBy { get; set; }

    }
}
