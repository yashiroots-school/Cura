using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CuraHMS.Data.Models.Tables;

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
        public string ContactNumber { get; set; }
        public string CreatedBy { get; set; }
        public string AmountInWords { get; set; }
        public virtual Tb_HospitalName Tb_Hospital { get; set; }  
    }
}
