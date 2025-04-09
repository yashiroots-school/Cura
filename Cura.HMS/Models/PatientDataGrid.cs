using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class PatientDataGrid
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
        public string AdvAmount { get; set; }

        public long? DoctorId { get; set; }
        public int? PatientTypeId { get; set; }
        public long? DepartmentId { get; set; }
        public DateTime LastVisitDate { get; set; }
        public DateTime Date { get; set; }
        public string IDBINumber { get; set; } = string.Empty;
    }

    public class HospitalVisit
    {
        public string CardNo { get; set; }
        public long TokenNo { get; set; }
        public long Id { get; set; }
        public string PatientName { get; set; }
        public string Age { get; set; }
        public DateTime Date { get; set; }
        public string Department { get; set; }
        public string Doctor { get; set; }
        public string Category { get; set; }
        public string DueAmount { get; set; }
        public DateTime LastVisitDate { get; set; }
        public string PurposeOfVisit { get; set; }
        public string NumberOfDays { get; set; }
        public string Remarks { get; set; }
        public string GenerateTokenDoctor { get; set; }
        public long PatientRegistrationId { get; set; }
        public long? DoctorId { get; set; }
        public long? DepartmentId { get; set; }
    }

   
}
