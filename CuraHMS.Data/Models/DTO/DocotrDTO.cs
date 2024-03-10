using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.DTO
{
    public class  DoctorDTO 
    {
        public long id { get; set; }
        public int doctorId { get; set; }
        public string doctorName { get; set; }
        public  DateTime?   visitDate { get; set; }

        public int? departmentId { get; set; }
    }
}
