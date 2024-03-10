using CuraHMS.DAL.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.Entities
{
    [Table(Name = "Tb_HospitalVisit")]
    public class HospitalVisit
    {
        [Identifier]
        public long Id { get; set; }
        public string TokenNo { get; set; }
        public long PatientRegistrationId { get; set; }
    }
}
