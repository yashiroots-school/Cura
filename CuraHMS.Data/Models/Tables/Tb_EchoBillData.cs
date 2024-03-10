using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_EchoBillData
    {
        [Key]
        public int EchoDataId { get; set; }
        public string EchoDataName { get; set; }
    }
}
