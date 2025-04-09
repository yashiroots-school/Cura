using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_StaffBillConcession
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PatientType { get; set; }

        [Required]
        public string Module { get; set; }

        [Required]
        public int Concession { get; set; }
    }
}
