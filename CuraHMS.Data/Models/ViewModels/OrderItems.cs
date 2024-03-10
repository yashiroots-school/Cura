using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class OrderItems
    {
        public List<PurchaseOrderItem> PurchaseOrderItem { get; set; }
        public List<Tb_ProductBillDataList> Tb_ProductBillDataList { get; set; }
    }
}
