using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
   public class POEditModel
    {
        public List<Tb_ProductTypeQty> Qty { get; set; }
        public List<Tb_Manufacture> Mftr { get; set; }
    }
}
