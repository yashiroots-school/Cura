using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_AdvanceAmount
    {
        [Key]
        public int AdvanceAmountID { get; set; }

        [ForeignKey("Tb_PatientRegistration")]
        public long PatientRegistrationId { get; set; }

        public DateTime PaidOn { get; set; }

        public decimal Amount { get; set; }

        public Tb_PatientRegistration Registration { get; set; }
        public string PaymentMode { get; set; }
    }
}
