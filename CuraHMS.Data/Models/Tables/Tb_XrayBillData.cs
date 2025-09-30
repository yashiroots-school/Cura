using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_XrayBillData
   {
        [Key]
        public int XrayDataId { get; set; }
        public string XrayDataName { get; set; }
   }
    public class Tb_CommonBillData
    {
        [Key]
        public int CommonDataId { get; set; }
        public string BillName { get; set; }
        public string BillCode { get; set; }
    }
}
