using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ENTBill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ENTBillId { get; set; }

        //[ForeignKey("Tb_PatientRegistration")]
        public long PatientRegistrationId { get; set; }

        //[ForeignKey("Tb_HospitalVisit")]
        public long? HospitalVisitId { get; set; }

        public int? ConsultancyBillDataId { get; set; }

        public DateTime BillDate { get; set; }

        public string BillNo { get; set; }

        public double TotalAmount { get; set; }

        public double DiscountAmount { get; set; }

        public double GrandTotalAmount { get; set; }

        public int DepartmentId { get; set; }

        public double ReceivedAmount { get; set; }

        public double DueAmount { get; set; }

        public int? ReturnBy { get; set; }

        public double ReceivedDueAmount { get; set; }

        public DateTime? ReceivedDueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public double ReturnAmount { get; set; }

        public int? ReturnUserId { get; set; }

        public long UserId { get; set; }

        public long? EditedUserId { get; set; }

        public bool? IsAdvancePayment { get; set; }

        public string PaymentMode { get; set; }

        public List<Tb_ENTBill_Items> Tb_ENTBill_Items { get; set; }
    }

    public class ENTBillDetails
    {
        public long PatientRegistrationId { get; set; }
        public string BatchNo { get; set; }
        public string CardNo { get; set; }
        public string AdmissionDate { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string DOB { get; set; }
        public int BloodGroup { get; set; }
        public string Age { get; set; }
        public string Profession { get; set; }
        public string ContactNumber { get; set; }
        public string ContactPerson { get; set; }
        public string Sex { get; set; }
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
        public string Select { get; set; }
        public string Institution { get; set; }
        public string CompanyName { get; set; }
        public string PolicyNumber { get; set; }
        public string AadhaarDocumentUpload { get; set; }
        public string PancardDocumentUpload { get; set; }
        public string BarcodeGenerater { get; set; }
        public string ThumbImpression { get; set; }
        public int NoOfDays { get; set; }
        public string Remarks { get; set; }
    }
}
