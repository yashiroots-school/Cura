using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_InPatientDataListItem
    {
        [Key]
        public int InPatientDataListItemID { get; set; }

        [ForeignKey("Tb_InPatientDataList")]
        public int InPatientDataListID { get; set; }

        public decimal DataListItemValue { get; set; }

        public bool IsDayBased { get; set; }

        public Tb_InPatientDataList DataList { get; set; }
    }
}
