using CuraHMS.Data.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class CommonPurchareStore
    {
        public List<PurchaseOrderItem> PurchaseOrderItem { get; set; }
        public List<Tb_ProductBillDataList> Tb_ProductBillDataList { get; set; }
    }
    public class DepartmentCommonPurchareStore
    {
        public List<DepartmentPurchaseOrderItem> DepartmentPurchaseOrderItem { get; set; }
        public List<Tb_ProductBillDataList> Tb_ProductBillDataList { get; set; }
    }

}
