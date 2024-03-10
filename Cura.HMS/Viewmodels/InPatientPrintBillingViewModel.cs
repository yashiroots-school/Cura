using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Viewmodels
{
    public class InPatientPrintBillingViewModel
    {
        public string PatientName { get; set; }
        public string PatientCardNo { get; set; }
        public long PatientRegistrationId { get; set; }
        public PatientRegistration Registration { get; set; }
        public List<AdvanceAmountDTO> Advances { get; set; }
        public List<InPatient_DataListDTO> DataList { get; set; }
        public List<PatientBedMovementTrackingDTO> PatientBed { get; set; }
        public decimal TotalCharges { get; set; }
        public decimal TotalAdvancePaid { get; set; }
        public decimal TotalBedCharges { get; set; }
        public decimal TotalReceiveAmount { get; set; }
        public decimal AdvanceAdjusted { get; set; }
        public decimal RefundDue { get; set; }
        public decimal AmountDue { get; set; }
    }
}
