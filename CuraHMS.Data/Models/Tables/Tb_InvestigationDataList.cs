using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_InvestigationDataList
    {
        [Key]
        public int InvestigationDataId { get; set; }

        [Required]
        [Display(Name = "Test Parameter")]
        public string InvestigationListItem { get; set; }

        [Required]
        [Display(Name = "Normal Value")]
        public string NormalValue { get; set; }

        [Required]
        [Display(Name = "Test Name")]
        [ForeignKey("Tb_InvestigationData")]
        public int InvestigationListId { get; set; }

        [Display(Name = "Unit")]
        public string Unit { get; set; }

        [Required]
        [Display(Name = "Category Name")]
        [ForeignKey("Tb_InvestigationCategory")]
        public int InvestigationCategoryId { get; set; }

       
        [Display(Name = "Default Value")]
        public string NegativeValue { get; set; }

        public bool? IsMultiNormalValue { get; set; }

        public Tb_InvestigationCategory Tb_InvestigationCategory { get; set; }

        public Tb_InvestigationData Tb_InvestigationData { get; set; }

    }
}
