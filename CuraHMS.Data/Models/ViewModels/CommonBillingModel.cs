using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class CommonBillingModel
    {
        public string type { get; set; }
        public long id { get; set; }
        public string patientName { get; set; }
        public string surName { get; set; }
        public DateTime? billDate { get; set; }
        public string billno { get; set; }
        public double? receivedAmount { get; set; }
        public double? advanceAmount { get; set; }
        public double? totalAmount { get; set; }
        public double? discountAmount { get; set; }
        public double? dueAmount { get; set; }
    }
}
