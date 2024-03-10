using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_MortuaryBillDataList
    {

        [Key]
        public int MortuaryListId { get; set; }
        public string MortuaryListName { get; set; }

        [ForeignKey("Tb_MortuaryBillData")]
        public int MortuaryDataId { get; set; }
        public Tb_MortuaryBillData Tb_MortuaryBillData { get; set; }
    }
}
