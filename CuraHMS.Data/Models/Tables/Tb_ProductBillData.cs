using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ProductBillData
    {            
        [Key]
        public int ProductDataId { get; set; }
        public string ProductDataName { get; set; }
    }
}

