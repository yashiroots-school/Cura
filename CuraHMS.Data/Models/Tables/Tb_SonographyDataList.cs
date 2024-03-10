using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_SonographyDataList
    {
        [Key]
        public int SonographyListId { get; set; }
        public string SonographyListName { get; set; }

        [ForeignKey(" Tb_SonographyData")]
        public int SonographyDataId { get; set; }
        public Tb_SonographyData Tb_SonographyData { get; set; }

    }
}
