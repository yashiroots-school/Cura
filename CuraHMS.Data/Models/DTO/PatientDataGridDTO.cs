using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.DTO
{
    public class PatientDataGridDTO
    {
        public long PatientRegistrationId { get; set; }
        public string Title { get; set; }
        public string CareOf { get; set; }
        public string CardNo { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Age { get; set; }
        public string ContactNumber { get; set; }
        public string Sex { get; set; }
        public string Address { get; set; }
        public string AadhaarNumber { get; set; }
        public string PatientType { get; set; }
        public string PatientCategory { get; set; }
        public string Company { get; set; }
        public string InsuranceProvider { get; set; }
        public string PolicyNumber { get; set; }
        public float AdvAmount { get; set; }
        public string Department { get; set; }
        public DateTime lastVisit { get; set; }
        public int? totalDays { get; set; }
        public double? lastReturnAmt { get; set; }
        public int? DoctorId { get; set; }
        public int? DepartmentId { get; set; }
        public string  Doctor { get; set; } 

    }
}
