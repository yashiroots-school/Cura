using System;
using System.Collections.Generic;
using System.Text;


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CuraHMS.Data.Models.Tables
{
    public class Tb_AdvanceSummary
    {
        [Key]
        public long AdvanceSummaryId { get; set; }
        [ForeignKey("PatientRegistrationId")]
        public long? PatientRegistrationId { get; set; }
        public Tb_PatientRegistration Tb_PatientRegistration { get; set; }

        public decimal? AdvanceAmount { get; set; }
        public decimal? PharmacyAmount { get; set; }
        public decimal? InpatientAmount { get; set; }
        public decimal? LabInvestigationAmount { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public long? TypeId { get; set; }
         
    }
}
