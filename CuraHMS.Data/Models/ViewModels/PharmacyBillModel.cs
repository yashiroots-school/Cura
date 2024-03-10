using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class PharmacyBillModel
    {
        public int srno { get; set; }
        public string pharmacySaleId { get; set; }
        public string patientName { get; set; }
        public string uhid { get; set; }
        public string billno { get; set; }
        public string dept { get; set; }
        public string doctor { get; set; }
        public bool IsReturn { get; set; }
        public int TotalRowCount { get; set; }
    }
}
