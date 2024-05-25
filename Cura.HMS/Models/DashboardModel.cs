using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class DashboardModel
    {
        public int InPatientCount { get; set; }
        public int OutPatientCount { get; set; }
        public int EmergencyCount { get; set; }
        public int InvestigationCount { get; set; }
        public int OperationCount { get; set; }
        public int DischargeCount { get; set; }
        public int DeathCount { get; set; }
        public int BirthCount { get; set; }
        //---x-rnik-
        public int PatientRegCount { get; set; }
        public int PatientHospitalVisitCount { get; set; }
        //--
    }
}
