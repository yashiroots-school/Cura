using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_EcgBillData
    {
        [Key]
        public int EcgDataId { get; set; }
        public string EcgDataName { get; set; }
    }
}
