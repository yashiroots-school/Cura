using CuraHMS.Data.Models.ViewModels;
using System;
using System.Collections.Generic;

namespace Cura.HMS.Viewmodels
{
    public class InPatientBillingViewModel
    {
        public string PatientName { get; set; }
        public string PatientCardNo { get; set; }
        public long PatientRegistrationId { get; set; }
        public List<AdvanceAmountDTO> Advances { get; set; }
        public List<InPatient_DataListDTO> DataList { get; set; }
        public List<PatientBedMovementTrackingDTO> PatientBed { get; set; }
        public int NoOfDays { get; set; }
        public List<Departments> Department { get; set; }
    }

    public class InPatient_DataListDTO
    {
        public int InPatientDataListID { get; set; }

        public string DataListName { get; set; }

        public int InPatientDataListItemID { get; set; }

        public decimal DataListItemValue { get; set; }

        public bool IsDayBased { get; set; }
    }

    public class PatientBedMovementTrackingDTO
    {
        public long Id { get; set; }
        public long BedID { get; set; }
        public long PatientRegistrationId { get; set; }
        public DateTime? AdmittedOn { get; set; }
        public DateTime? DischargedOn { get; set; }
        public DateTime? TransferOn { get; set; }
        public decimal Cost { get; set; }
        public decimal TotalAmount { get; set; }
        public string RoomCode{ get; set; }
        public string Building { get; set; }
        public string BedCode { get; set; }
        public string PatientName { get; set; }
        public string CardNo { get; set; }
        public string TotalDays { get; set; }
        public string TotalHours { get; set; }
        public decimal? DoctorCharges { get; set; }
        public decimal? NurshingCharges { get; set; }
    }
}
