using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_XrayBillDataList
    {
        [Key]
        public int XrayListId { get; set; }
        public string XrayListName { get; set; }

        [ForeignKey("Tb_XrayBillData")]
        public int XrayDataId { get; set; }
        public Tb_XrayBillData Tb_XrayBillData { get; set; }

    }
}
