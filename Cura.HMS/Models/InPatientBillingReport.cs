using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class InPatientBillingReport
    {
        public long id { get; set; }
        public long InvoiceNo { get; set; }
        public string BillDate { get; set; }
        public string PatientName { get; set; }
        public string CardNo { get; set; }
        public decimal TotalCharges { get; set; }
        public decimal TotalAdvanceReceived { get; set; }
        public decimal TotalAdvanceAdjusted { get; set; }
        public decimal TotalAmountPaid { get; set; }
        public decimal TotalAmountReturned { get; set; }
        public decimal GrandTotal { get; set; }
        public string CreatedBy { get; set; }
    }

    public class PrintInPatientBillingReport
    {
        public List<InPatientBillingReport> billingReportSummary { get; set; }
        public decimal TotalCharges { get; set; }
        public decimal TotalAdvanceReceived { get; set; }
        public decimal TotalAdvanceAdjusted { get; set; }
        public decimal TotalAmountPaid { get; set; }
        public decimal TotalAmountReturned { get; set; }
        public decimal GrandTotal { get; set; }
    }
}
