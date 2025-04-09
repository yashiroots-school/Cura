using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class HospitalVisitReportData
    {
        public string Id { get; set; }
        public string CardNo { get; set; }
        public string Date { get; set; }
        public string GenerateTokenDoctor { get; set; }
        public string PatientName { get; set; }
        public string Sex { get; set; }
        public string AgeYMD { get; set; }
        public string Title_CareOf { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
        public string Department { get; set; }
        public string Doctor { get; set; }
    }
}
