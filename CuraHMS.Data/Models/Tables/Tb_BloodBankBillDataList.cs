using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_BloodBankBillDataList
    {

        [Key]
        public int BloodBankListId { get; set; }
        public string BloodBankListName { get; set; }

        [ForeignKey("Tb_BloodBankBillData")]
        public int BloodBankDataId { get; set; }
        public Tb_BloodBankBillData Tb_BloodBankBillData { get; set; }
    }
}
