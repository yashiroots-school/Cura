using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_BuildingTypes
    {
        public static object BuildingBlockName { get; set; }
        [Key]
        public int Bulid { get; set; }
        [Required(ErrorMessage = "Enter BuldingBlockName ")]
        [Display(Name = "Bulding Block Name")]
        public string BuldingBlockName { get; set; }
        [Required(ErrorMessage = "NoofFloors ")]
        [Display(Name = "No of Floors")]
        public string NoofFloors { get; set; }
    }
}
