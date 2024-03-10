using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public  class Tb_OutPatientBillDataList
    {
          [Key]
        public int OutPatientListId { get; set; }
        public string OutPatientListName { get; set; }

        [ForeignKey("Tb_OutPatientBillData")]
        public int OutPatientDataId { get; set; }
        public Tb_OutPatientBillData Tb_OutPatientBillData { get; set; }


    }
}
