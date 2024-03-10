using System;
using System.Collections.Generic;
using System.Text;


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CuraHMS.Data.Models.Tables
{
    public class Tb_PharmacySaleDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PharmacySaleId { get; set; }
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
        public string BillNo { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? GSTAmount { get; set; }
        public decimal? GrandTotal { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public decimal? DueAmount { get; set; }
        public int? DepartmentId { get; set; }
        public string Description { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public decimal? ReceivedDueAmount { get; set; }
        public DateTime? ReceivedDueDate { get; set; }
        public int? PatientType { get; set; }
        public int? DoctorId { get; set; }

        public List<Tb_PharmacySaleItemDetails> Tb_PharmacySaleItemDetails { get; set; }
        public List<Tb_AdvanceInfoDetails> Tb_AdvanceInfoDetails { get; set; }

    }

}
