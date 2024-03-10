using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class InvestigationDiseaseModel
    {
        [Required]
        [Display(Name = "Test Name")]
        public int InvestigationListId { get; set; }

        [Required]
        [Display(Name = "Test Parameter")]
        public int InvestigationDataId { get; set; }

        [Required]
        [Display(Name = "Positive Value")]
        public string NegativeValue { get; set; }

        [Required]
        [Display(Name = "Disease")]
        public string Disease { get; set; }


    }
}
