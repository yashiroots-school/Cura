using System;

namespace CuraHMS.Data.Models.ViewModels
{
    public class RespiBillItem
    {
        public long Id { get; set; }
        public long HospitalVisitNo { get; set; }
        public long RespiBillItemId { get; set; }
        public long? RespiDataId { get; set; }
        public long RespiBillId { get; set; }
        public string PatientName { get; set; }
        public string CardNo { get; set; }
        public string Dept { get; set; }
        public string Doctor { get; set; }
        public string Item { get; set; }
        public string BillNo { get; set; }
        public double TotalAmount { get; set; }
        public DateTime? BillDate { get; set; }
        public double Amount { get; set; }
        public double ReceivedAmount { get; set; }
        public DateTime? ReturnDate { get; set; }
        public DateTime? ReturnBillDate { get; set; }
        public double? ReturnAmount { get; set; }
        public decimal? AdvanceAmount { get; set; }
        public double? DueAmount { get; set; }
        public bool IsCanceled { get; set; }
        public int? CancelledBy { get; set; }
        public string CreatedBy { get; set; }
    }

    public class RespiTotalRecord
    {
        public int TotalRecord { get; set; }
    }
}
