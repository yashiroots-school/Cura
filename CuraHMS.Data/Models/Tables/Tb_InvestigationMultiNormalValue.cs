using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_InvestigationMultiNormalValue
    {
        [Key]
        public int NormalValueId { get; set; }
        [ForeignKey("Tb_InvestigationDataList")]
        public int InvestigationDataId { get; set; }
        public string Items { get; set; }
    }
}
