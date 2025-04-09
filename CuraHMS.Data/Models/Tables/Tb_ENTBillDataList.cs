using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ENTBillDataList
    {
        [Key]
        public int ENTListId { get; set; }
        public string ENTListName { get; set; }

        [ForeignKey("Tb_ENTBillData")]
        public int ENTDataId { get; set; }
        public Tb_ENTBillData Tb_ENTBillData { get; set; }
    }
}
