using System;
using System.Collections.Generic;
using System.Text;


namespace CuraHMS.Data.Models.ViewModels
{
    public class ENTBillModel
    {
        public long ENTBillId { get; set; }
        public double TotalAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double GrandTotal { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public List<ENTBillItem> ENTBillItems { get; set; }
        public AdvanceSummary AdvanceSummary { get; set; }
    }

    public class ENTBillItem
    {
        public long ENTBillItemId { get; set; }
        public long ENTBillId { get; set; }
        public long ENTDataId { get; set; }
        public double Amount { get; set; }
    }
}

