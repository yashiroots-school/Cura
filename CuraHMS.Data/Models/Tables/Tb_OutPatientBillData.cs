using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_OutPatientBillData
    {
        [Key]
       public int OutPatientDataId { get; set; }
        public string OutPatientDataName { get; set; }


    }
}
