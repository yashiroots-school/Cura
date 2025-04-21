using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_HospitalVisit
    {
        public string TokenNo { get; set; }

        public DateTime Date { get; set; }

        public string Department { get; set; }

        public string Doctor { get; set; }

        public string GenerateTokenDoctor { get; set; }

        //public string ConsultationId { get; set; }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public int? UserId { get; set; }

        public bool FreeConsultation { get; set; }

        public string ReferedDoctor { get; set; }

        public bool IsActive { get; set; }

        public long? DepartmentId { get; set; }

        public long? DoctorId { get; set; }

        //[ForeignKey("Tb_DataListItem")]
        public int? PatientType { get; set; }
        //public virtual Tb_DataListItem Tb_DataListItem { get; set; }

        public long? ReferedDoctorId { get; set; }

        [ForeignKey("Tb_PatientRegistration")]
        public long? PatientRegistrationId { get; set; }
        public virtual Tb_PatientRegistration Tb_PatientRegistration { get; set; }
        public string PaymentMode { get; set; }
        public bool IsWithoutFile { get; set; }
        //public double? TotalAmount { get; set; }
        //public double? ReceivedAmount { get; set; }
        //public int? ConsultancyBillDataId { get; set; }

    }
}
