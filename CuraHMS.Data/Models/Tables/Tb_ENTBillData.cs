using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ENTBillData
    {
        [Key]
        public int ENTDataId { get; set; }
        public string ENTDataName { get; set; }

    }
}
