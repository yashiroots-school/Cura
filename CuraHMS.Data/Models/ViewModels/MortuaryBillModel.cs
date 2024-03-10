using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class MortuaryBillModel
    {
        public int MortuaryBillId { get; set; }
        public double TotalAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double GrandTotal { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public List<MortuaryBillItem> MortuaryBillItems { get; set; }
        public AdvanceSummary AdvanceSummary { get; set; }

    }

    public class MortuaryBillItem
    {
        public int MortuaryBillItemId { get; set; }
        public int MortuaryBillId { get; set; }
        public int MortuaryDataId { get; set; }
        public double Amount { get; set; }
    }
}
