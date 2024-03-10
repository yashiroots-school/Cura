using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models.Tables
{
    public class Tb_PatientRegistration
    {
        
       [Key]
       [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PatientRegistrationId { get; set; }
        public string BatchNo { get; set; }
        public string CardNo { get; set; }
        public DateTime AdmissionDate { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime DOB { get; set; }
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


    }
}
