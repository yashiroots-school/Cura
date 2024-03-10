using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class PhysiotherapyBillModel
    {
        public int PhysiotherapyBillId { get; set; }
        public double TotalAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double GrandTotal { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public List<PhysiotherapyBillItem> PhysiotherapyBillItems { get; set; }
        public AdvanceSummary AdvanceSummary { get; set; }

    }

    public class PhysiotherapyBillItem
    {
        public int PhysiotherapyBillItemId { get; set; }
        public int PhysiotherapyBillId { get; set; }
        public int PhysiotherapyDataId { get; set; }
        public double Amount { get; set; }
    }
}
