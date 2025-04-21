using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EchoBillItems
    {
        public long id { get; set; }
        public long HospitalVisitNo { get; set; }
        public long EchoBillItemId { get; set; }
        public long? EchoDataId { get; set; }
        public long EchoBillId { get; set; }
        public string PatientName { get; set; }
        public string CardNo { get; set; }
        public string Dept { get; set; }
        public string Doctor { get; set; }
        public string Item { get; set; }
        public string BillNo { get; set; }
        public double TotalAmount { get; set; }
        public DateTime BillDate { get; set; }
        public double Amount { get; set; }
        public int Quantity { get; set; }
        public double ReceivedAmount { get; set; }
        public DateTime ReturnDate { get; set; }
        public DateTime? ReturnBillDate { get; set; }
        public double? ReturnAmount { get; set; }
        public decimal? AdvanceAmount { get; set; }
        public double DueAmount { get; set; }
        public string CreatedBy { get; set; }
        public double DiscountAmount { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool? refundItem { get; set; }
    }
}
