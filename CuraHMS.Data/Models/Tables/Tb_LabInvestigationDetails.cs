using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_LabInvestigationDetails
    {
        [Key]
        public long LabInvestigationDetailId { get; set; }

        [ForeignKey("Tb_InvestigationDataList")]
        public int InvestigationDataId { get; set; }

        public string Result { get; set; }

        [ForeignKey("Tb_LabInvestigation")]
        public long LabInvestigationId { get; set; }

        public string NormalValue { get; set; }
        public DateTime? SavedDate { get; set; }

        public virtual Tb_InvestigationDataList Tb_InvestigationDataList { get; set; }

        public virtual Tb_LabInvestigation Tb_LabInvestigation { get; set; }
    }
}
