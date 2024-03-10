using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_FinalSettelment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FinalSettelmentId { get; set; }
        public int TokenId { get; set; }
        public int HospitalVisitId { get; set; }
        public DateTime SettelmentDate { get; set; }
        public string BillNo { get; set; }
        public double SettelmentAmount { get; set; }
        public int Discount { get; set; }
        public int SettelmentBy { get; set; }
    }
}
