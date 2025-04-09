using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class PharmacySaleModel : PatientRegistration
    {
        public PharmacySaleModel()
        {

        }
        public long PharmacySaleId { get; set; }
        public long PatientRegistrationId { get; set; }
        public string PatientName { get; set; }
        public string CardNo { get; set; }
        public string Age { get; set; }
        public string Sex { get; set; }
        public string Address { get; set; }
        public string Company { get; set; }
        public string Insurance { get; set; }
        public string PolicyNumber { get; set; }
        public string BillNo { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? GSTAmount { get; set; }
        public decimal? SGST { get; set; }
        public decimal? CGST { get; set; }
        public decimal? GrandTotal { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public decimal? DueAmount { get; set; }
        public int? DepartmentId { get; set; }
        public string Description { get; set; }
        public bool IsReturn { get; set; }
        public bool InPatient { get; set; }

        public string PatientType { get; set; }
        public int? DoctorId { get; set; }

        public List<ProductInformationModel> ProductInformationModel { get; set; }
        public List<PharmacySaleItem> PharmacySaleItem { get; set; }
        //public List<AdvanceAmountDTOModel> Advances { get; set; }

        public List<StoreModel> StoreModel { get; set; }

        public AdvanceSummary AdvanceSummary { get; set; }
        public List<Departments> Department { get; set; }
        //publiobjAdv.PatientRegistrationIdc string PatientName { get; set; }
        ////pubobjAdv.AdvanceAmountlic string PatientCardNo { get; set; }
        //publiobjAdv.PharmacyAmountc long PatientRegistrationId { get; set; }
        //publiobjAdv.InpatientAmountc List<ProductInformationModel> ProductInformationModel { get; set; }
        //publiobjAdv.LabInvestigationAmountc List<AdvanceAmountDTOModel> Advances { get; set; }
        ////pubobjAdv.CreatedDatelic List<InPatient_DataListDTO> DataList { get; set; }
        ////pubobjAdv.CreatedBylic List<PatientBedMovementTrackingDTO> PatientBed { get; set; }
        //publiobjAdv.TypeIdc int NoOfDays { get; set; }

        public List<PharmacySaleDetails> PharmacySaleDetails { get; set; }
        public bool NonHospiatalPatient { get; set; }
    }


    public class PharmacySaleItem
    {
        public long PharmacySaleItemId { get; set; }
        public long PharmacySaleId { get; set; }
        public long ProductInformationId { get; set; }
        public string ProductName { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? GST { get; set; }
        public decimal? SGST { get; set; }
        public decimal? CGST { get; set; }
        public decimal? Amount { get; set; }
        public decimal? TaxwithAmount { get; set; }
        public string Batch { get; set; }
    }

    public class PharmacySalePdfModel
    {
        public decimal? TotalAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? GSTAmount { get; set; }
        public decimal? SGST { get; set; }
        public decimal? CGST { get; set; }
        public decimal? GrandTotal { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public decimal? DueAmount { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public List<PharmacySaleModel> PharmacySaleModel { get; set; }
    }
    public class AdvanceAmountDTOModel
    {
        public int AdvanceAmountID { get; set; }

        public long PatientRegistrationId { get; set; }

        public DateTime? PaidOn { get; set; }

        public decimal Amount { get; set; }

        public string PatientName { get; set; }

        public string PaitentCardNo { get; set; }

        public decimal Total { get; set; }
    }


    public class AdvanceSummary
    {
        public long AdvanceSummaryId { get; set; }
        public long? PatientRegistrationId { get; set; }
        public decimal? AdvanceAmount { get; set; }
        public decimal? PharmacyAmount { get; set; }
        public decimal? InpatientAmount { get; set; }
        public decimal? LabInvestigationAmount { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public long? TypeId { get; set; }

    }


}
