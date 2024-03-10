using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class XrayBillModel
    {
        public int XrayBillId { get; set; }
        public double TotalAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double GrandTotal { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public List<XrayBillItem> XrayBillItems { get; set; }
        public AdvanceSummary AdvanceSummary { get; set; }
    }
    public class XrayBillItem
    {
        public int XrayBillItemId { get; set; }
        public int XrayBillId { get; set; }
        public int XrayDataId { get; set; }
        public double Amount { get; set; }
    }
}
