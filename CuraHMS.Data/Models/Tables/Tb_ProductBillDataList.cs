using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_ProductBillDataList
    {
            
        [Key]
        public int ProductListId { get; set; }
        public string ProductListName { get; set; }

        [ForeignKey("Tb_ProductBillData")]
        public int ProductDataId { get; set; }
        public Tb_ProductBillData Tb_ProductBillDatas { get; set; }
    }

}
