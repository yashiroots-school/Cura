using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_BloodBankBillData
    {
        [Key]
        public int BloodBankDataId { get; set; }
        public string BloodBankDataName { get; set; }

    }
}
