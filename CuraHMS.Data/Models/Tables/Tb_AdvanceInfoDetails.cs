using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CuraHMS.Data.Models.Tables
{
    public class Tb_AdvanceInfoDetails
    {
        [Key]
        public long AdvanceInfoId { get; set; }
        [ForeignKey("PharmacySaleId")]
        public long PharmacySaleId { get; set; }
        public Tb_PharmacySaleDetails Tb_PharmacySaleDetails { get; set; }

        public decimal? Amount { get; set; }
        public DateTime? PaidOn { get; set; }

    }
}
