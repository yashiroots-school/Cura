using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.Views
{
    public partial class Doctor_Visit
    {
        public int Id { get; set; }
        public string ActiveToken { get; set; }
    }

    public partial class Doctor_Visit_InActiveToken
    {
        public int Id { get; set; }
        public string ActiveToken { get; set; }
    }

    public class DoctorVisitList
    {
        public long? PatientId { get; set; }
        public string Department { get; set; }
        public string TokenNo { get; set; }
        public string PatientName { get; set; }
        public string Doctor { get; set; }
        public string ContactNo  { get; set; }
        public string CardNo { get; set; }
        public long OPDNO { get; set; }

    }
}
