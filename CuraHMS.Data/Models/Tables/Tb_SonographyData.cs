using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_SonographyData
    {
        [Key]
        public int SonographyDataId { get; set; }
        public string SonographyDataName { get; set; }
    }
}
