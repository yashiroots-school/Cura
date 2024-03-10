using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class AdmintPatient
    {
        public int Id { get; set; }
        public DateTime AdmitDate { get; set; }
        public string BedNo { get; set; }
        public string SelectBed { get; set; }
        public string RoomType { get; set; }
        public string RoomNo { get; set; }
        public int DepartmentId { get; set; }
        public long DoctorId { get; set; }
        public string Language { get; set; }
        public long PatientRegistrationId { get; set; }
        public string PatientName { get; set; }
        public string CareOf { get; set; }
        public string Gender { get; set; }
        public string Age { get; set; }
        public string Aadhaar { get; set; }
        public string ContactNum { get; set; }
        public string Address { get; set; }
    }
}
