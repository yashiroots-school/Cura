using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EcgBillModel
    {
        public int EcgBillId { get; set; }
        public double TotalAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double GrandTotal { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public List<EcgBillItem> EcgBillItems { get; set; }
        public AdvanceSummary AdvanceSummary { get; set; }

    }

    public class EcgBillItem
    {
        public int EcgBillItemId { get; set; }
        public int EcgBillId { get; set; }
        public int EcgDataId { get; set; }
        public double Amount { get; set; }
    }
}
