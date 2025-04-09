using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_GastroBillDataList
    {
        [Key]
        public int GastroListId { get; set; }
        public string GastroListName { get; set; }

        [ForeignKey("Tb_GastroBillData")]
        public int GastroDataId { get; set; }
        public Tb_GastroBillData Tb_GastroBillData { get; set; }
    }
}
