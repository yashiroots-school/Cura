using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class AmbulanceBillItemModel
    {
        public long AmbulanceBillItemId { get; set; }
        public long? AmbulanceDataId { get; set; }
        public long AmbulanceBillId { get; set; }
        public string PatientName { get; set; }
        public string Item { get; set; }
        public string BillNo { get; set; }
        public DateTime BillDate { get; set; }
        public double Amount { get; set; }
        public double ReceivedAmount { get; set; }
    }
}
