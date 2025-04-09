using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_DischargeSummary
    {
        [Key]
        public long DischargeId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public string VisitNo { get; set; }
        public string AgeAndSex { get; set; }
        public string AttenderName { get; set; }
        public string Address { get; set; }
        public string ClinicalType { get; set; }
        public DateTime DischargeDate { get; set; }
        public TimeSpan DischargeTime { get; set; }
        public string PhysicalFindings { get; set; }
        public string Treatement { get; set; }
        public string Discussion { get; set; }
        public string VerifiedBy { get; set; }
        public string PreparedBy { get; set; }
        public string FollowedUp { get; set; }
        public string CaseHistory { get; set; }
        public string Restriction { get; set; }
        public string Died { get; set; }
        public string Diagnosis { get; set; }
        public string otherMedicine { get; set; }
        public string cardNo { get; set; }
        public string Remarks { get; set; }
        public virtual IEnumerable<Tb_AdviceOnDischarge> Tb_AdviceOnDischarge { get; set; }
    }
    public class Tb_AdviceOnDischarge
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public long DischargeId { get; set; }
        public string MedicineName { get; set; }
        public string Timing { get; set; }
        public string Does { get; set; }
        public string Route { get; set; }
        public string NoOfDays { get; set; }
        [ForeignKey("DischargeId")]
        public virtual Tb_DischargeSummary Tb_DischargeSummary { get; set; }
    }
}
