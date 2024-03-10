using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class OPDBillModel
    {
        public int OPDBillId { get; set; }
        public double TotalAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double GrandTotal { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public List<OPDBillItem> OPDBillItems { get; set; }
        public AdvanceSummary AdvanceSummary { get; set; }

    }

    public class OPDBillItem
    {
        public int OPDBillItemId { get; set; }
        public int OPDBillId { get; set; }
        public int OPDDataId { get; set; }
        public double Amount { get; set; }
    }
}
