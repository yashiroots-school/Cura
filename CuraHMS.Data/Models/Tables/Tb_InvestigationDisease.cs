using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_InvestigationDisease
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [ForeignKey("Tb_InvestigationData")]
        public int TestNameId { get; set; }

        [Display(Name = "Test Parameter")]
        [ForeignKey("Tb_InvestigationDataList")]
        public int InvestigationDataId { get; set; }
        public string NegativeValue { get; set; }
        public string Disease { get; set; }
        public bool isActive { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string EditedBy { get; set; }
        public DateTime? EditedDate { get; set; }

        public virtual Tb_InvestigationData Tb_InvestigationData { get; set; }

        public virtual Tb_InvestigationDataList Tb_InvestigationDataList { get; set; }
    }
}
