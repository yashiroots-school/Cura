using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class LabBillingModels
    {
        public int Id{ get; set; }
        public string Name { get; set; }
        public string Amount { get; set; }
        public long LabBillItemId { get; set; }
        public long LabBillId { get; set; }
        public string BillNo { get; set; }
        public Double TestAmount { get; set; }
        public Nullable<int> Quantity { get; set; }
        public double DiscountAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
    }
}
