using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Views
{
    public partial class VW_GetPatientDetails
    {
        public int? Id { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? DOB { get; set; }
        public string IDBINumber { get; set; }
        public string BedNo { get; set; }
        public string SelectBed { get; set; }
        public string RoomType { get; set; }
        public string Sex { get; set; }
        public string Language { get; set; }
        [Key]
        public long? PatientId { get; set; }
        public string RoomNo { get; set; }
        public long? DoctorId { get; set; }
        public int? DepartmentId { get; set; }
        public bool? isActive { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string BloodGroup { get; set; }
        public string Age { get; set; }
        public string Profession { get; set; }
        public string ContactNumber { get; set; }
        public string ContactPerson { get; set; }
        public string MaritalStatus { get; set; }
        public string AlternativeNumber { get; set; }
        public string EmailId { get; set; }
        public string District { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Tehsil { get; set; }
        public string Village { get; set; }
        public string Country { get; set; }
        public string Address { get; set; }
        public string AadhaarNumber { get; set; }
        public string PancardNumber { get; set; }
        public string Institution { get; set; }
        public string CompanyName { get; set; }
        public string PolicyNumber { get; set; }
        public string AadhaarDocumentUpload { get; set; }
        public string PancardDocumentUpload { get; set; }
        public string BarcodeGenerater { get; set; }
        public string ThumbImpression { get; set; }
        public string CareOf { get; set; }
        public string ImagePatient { get; set; }
        public string Religion { get; set; }
        public bool? InPatient { get; set; }
        public string RegisteredBy { get; set; }
        public string EditedBy { get; set; }
        public DateTime? EditedOn { get; set; }
        public bool? isCancelled { get; set; } 
        public string CancelledBy { get; set; }
        public DateTime? CancelledOn { get; set; }
        public string CardNo { get; set; }
        public string BatchNo { get; set; }
        public decimal? AdvanceAmountBalance { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string Department { get; set; }
        public string PatientType { get; set; }
        public string DoctorName { get; set; }
    }
}
