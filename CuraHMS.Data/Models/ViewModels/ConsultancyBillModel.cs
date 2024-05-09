using CuraHMS.Data.Models.Tables;
using System;

namespace CuraHMS.Data.Models.ViewModels
{
    public class ConsultancyBillModel
    {
        public long ConsultancyBillId { get; set; }
        public DateTime BillDate { get; set; }
        public string Name{ get; set; }
        public string ContactNumber { get; set; }
        public string CardNo { get; set; }
        public string Doctor { get; set; }
        public string Department { get; set; }
        public double TotalAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double ReturnAmount { get; set; }
        public double DueAmount { get; set; }
        public string AmountInWords { get; set; }
        public string CreatedBy { get; set; }
        public  string ConsultancyDataName { get; set; }
    }
}
