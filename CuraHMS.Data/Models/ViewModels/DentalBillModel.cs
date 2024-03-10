using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class DentalBillModel
    {
        public int DentalBillId { get; set; }
        public double TotalAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double GrandTotal { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public List<DentalBillItem> DentalBillItems { get; set; }
        public AdvanceSummary AdvanceSummary { get; set; }

    }

    public class DentalBillItem
    {
        public int DentalBillItemId { get; set; }
        public int DentalBillId { get; set; }
        public int DentalDataId { get; set; }

    }
}