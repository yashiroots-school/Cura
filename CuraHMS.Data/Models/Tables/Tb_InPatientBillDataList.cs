using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_InPatientBillDataList
    {
        [Key]
        public int InPatientBillListId { get; set; }
        public string InPatientBillListName { get; set; }

        [ForeignKey("Tb_InPatientBillData")]
        public int PatientBillDataId { get; set; }
        public Tb_InPatientBillData Tb_InPatientBillData { get; set; }
    }
}
