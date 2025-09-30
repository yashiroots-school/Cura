using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Viewmodels
{
    public class AdvanceRefundViewModel
    {
        public long PatientRegId { get; set; }
        public decimal Amount { get; set; }

        public List<AdvanceRefundDTO> NewAmountList { get; set; }

        public AdvanceRefundViewModel()
        {
            this.NewAmountList = new List<AdvanceRefundDTO>();
        }
    }

    public class AdvanceRefundDTO
    {
      
        public int AdvanceAmountID { get; set; }

        public long PatientRegistrationId { get; set; }

        public DateTime PaidOn { get; set; }

        public decimal Amount { get; set; }

        public string PaymentMode { get; set; }
    }
    public class SimpleAdvanceRefundDTO
    {
        public decimal Amount { get; set; }
        public string PaidOn { get; set; }
    }
    //public class SimpleInPatient_DataListDTO
    //{
    //    public string item { get; set; }
    //    public string amount { get; set; }
    //    public string qty { get; set; }
    //    public string baseAmt { get; set; }
    //}
}
