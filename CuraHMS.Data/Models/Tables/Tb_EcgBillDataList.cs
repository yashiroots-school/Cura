using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_EcgBillDataList
    {

        [Key]
        public int EcgListId { get; set; }
        public string EcgListName { get; set; }

        [ForeignKey("Tb_EcgBillData")]
        public int EcgDataId { get; set; }
        public Tb_EcgBillData Tb_EcgBillData { get; set; }
    }
}
