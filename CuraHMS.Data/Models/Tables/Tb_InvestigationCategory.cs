using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_InvestigationCategory
    {
        [Key]
        public int InvestigationCategoryId { get; set; }

        [Required]
        [Display(Name = "Category Name")]
        public string InvestigationCategoryName { get; set; }
    }
}
