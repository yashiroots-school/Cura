using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_GastroBillData
    {
        [Key]
        public int GastroDataId { get; set; }
        public string GastroDataName { get; set; }
    }
}
