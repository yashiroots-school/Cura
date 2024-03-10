using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class BloodBankBillModel
    {
        public int BloodBankBillId { get; set; }
        public double TotalAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double GrandTotal { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public List<BloodBankBillItem> BloodBankBillItems { get; set; }
        public AdvanceSummary AdvanceSummary { get; set; }

    }

    public class BloodBankBillItem
    {
        public int BloodBankBillItemId { get; set; }
        public int BloodBankBillId { get; set; }
        public int BloodBankDataId { get; set; }
        public double Amount { get; set; }
    }
}
