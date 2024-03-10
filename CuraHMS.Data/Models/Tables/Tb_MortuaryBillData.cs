using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_MortuaryBillData
    {
        [Key]
        public int MortuaryDataId { get; set; }
        public string MortuaryDataName { get; set; }
    }
}
