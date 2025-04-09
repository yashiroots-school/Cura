using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_RespiBillData
    {
        [Key]
        public int RespiDataId { get; set; }
        public string RespiDataName { get; set; }
    }
}
