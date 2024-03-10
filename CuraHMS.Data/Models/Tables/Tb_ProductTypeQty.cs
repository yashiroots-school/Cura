using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ProductTypeQty
    {
        [Key]
        public int ProductQtyIs { get; set; }
        public string ProductQty { get; set; }
    }
}
