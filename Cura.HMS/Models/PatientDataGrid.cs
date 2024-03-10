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
    }
   
}
