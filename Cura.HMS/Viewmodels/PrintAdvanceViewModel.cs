using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Viewmodels
{
    public class PrintAdvanceViewModel
    {
        public string InvoiceNum { get; set; }
        public string patientName { get; set; }
        public string CardNo { get; set; }
        public DateTime PaidOn { get; set; }
        public decimal Amount { get; set; }
        public decimal TotalBalance { get; set; }
        public string CompanyName { get; set; }
    }
}
