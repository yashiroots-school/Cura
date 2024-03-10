using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_EchoBillDataList
    {
        [Key]
        public int EchoListId { get; set; }
        public string EchoListName { get; set; }

        [ForeignKey("Tb_EchoBillData")]
        public int EchoDataId { get; set; }
        public Tb_EchoBillData Tb_EchoBillData { get; set; }
    }
}
