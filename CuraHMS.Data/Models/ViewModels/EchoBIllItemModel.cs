using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EchoBIllItemModel
    {
        public long EchoBillItemId { get; set; }
        public long? EchoDataId { get; set; }
        public long EchoBillId { get; set; }
        public string PatientName { get; set; }
        public string Item { get; set; }
        public string BillNo { get; set; }
        public DateTime BillDate { get; set; }
        public string Amount { get; set; }
        public string ReceivedAmount { get; set; }
        public string ReturnAmount { get; set; }
        public string DueAmount { get; set; }
        public int? Quantity { get; set; }
        public Double TotalAmount { get; set; }
        public DateTime ReturnBillDate { get; set; }
        public string CardNo { get; set; }
        public string Dept { get; set; }
        public string Doctor { get; set; }
        public string DiscountAmount { get; set; }
       
        public string Destination { get; set; } = string.Empty;
    }
}
