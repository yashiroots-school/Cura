using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class PayDuesModel
    {
        public long PharmacySaleId { get; set; }
        public string PatientName { get; set; }
        public string ProductName { get; set; }
        public string ExpiryDate { get; set; }
        public string Batch { get; set; }
        public decimal? Quantity { get; set; }
        public string MedicineType { get; set; }
        public string BillNo { get; set; }
        public decimal? DueAmount { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public decimal? ReceivedDueAmount { get; set; }
        public string CreatedDate { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}
