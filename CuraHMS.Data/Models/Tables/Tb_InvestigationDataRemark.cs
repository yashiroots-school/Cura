using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_InvestigationDataRemark
    {
        [Key]
        public int InvestigationListId { get; set; }

        [Required]
        [Display(Name = "Remark")]
        public string InvestigationTestRemark { get; set; }
        public string Description { get; set; }
    }
}
