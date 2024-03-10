using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_InPatientBillData
    {
        [Key]
        public int PatientBillDataId { get; set; }
        public string PatientBillDataName { get; set; }

    }
}
