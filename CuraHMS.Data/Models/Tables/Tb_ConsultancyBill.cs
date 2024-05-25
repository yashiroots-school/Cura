using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CuraHMS.Data.Models.ViewModels;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ConsultancyBill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ConsultancyBillId { get; set; }

        public DateTime BillDate { get; set; }

        [ForeignKey("Tb_PatientRegistration")]
        public long PatientRegistrationId { get; set; }

        public long UserId { get; set; }
        public int? ReturnUserId { get; set; }
        public DateTime? ReturnDatetime { get; set; }

        [ForeignKey("Tb_HospitalVisit")]
        public long? HospitalVisitId { get; set; }

        [ForeignKey("Tb_ConsultancyBillData")]
        public int? ConsultancyBillDataId { get; set; }

        public double TotalAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double ReturnAmount { get; set; }
        public double DueAmount { get; set; }
        //public  string AmountInWords { get; set; }

        public long? EditedUserId { get; set; }

        public virtual Tb_HospitalVisit Tb_HospitalVisit { get; set; }
        public virtual Tb_PatientRegistration Tb_PatientRegistration { get; set; }
        public virtual Tb_ConsultancyBillData Tb_ConsultancyBillData { get; set; }

        public static implicit operator Tb_ConsultancyBill(ConsultancyBillModel v)
        {
            throw new NotImplementedException();
        }
    }

    
}
