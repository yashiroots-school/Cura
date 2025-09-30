using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Viewmodels
{
    public class AdvanceAmountViewModel
    {
        public long PatientRegId { get; set; }
        public decimal Amount { get; set; }
       
        public List<AdvanceAmountDTO> AmountList { get; set; }

        public AdvanceAmountViewModel()
        {
            this.AmountList = new List<AdvanceAmountDTO>();
        }
    }

    public class AdvanceAmountDTO
    {
        public int id { get; set; }
        public int AdvanceAmountID { get; set; }

        public long PatientRegistrationId { get; set; }

        public DateTime PaidOn { get; set; }

        public decimal Amount { get; set; }

        public string PatientName { get; set; }

        public string PaitentCardNo { get; set; }

        public decimal Total { get; set; }
        public string createdBy { get; set; }

    }
    public class SimpleAdvanceDTO
    {
        public decimal Amount { get; set; }
        public string PaidOn { get; set; }
    }
    public class SimpleInPatient_DataListDTO
    {
        public string item { get; set; }
        public string amount { get; set; }
        public string qty { get; set; }
        public string baseAmt { get; set; }
    }
}
