using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_RespiBillDataList
    {
        [Key]
        public int RespiListId { get; set; }
        public string RespiListName { get; set; }

        [ForeignKey("Tb_ENTBillData")]
        public int RespiDataId { get; set; }
        public Tb_RespiBillData Tb_RespiBillData { get; set; }
    }
}
