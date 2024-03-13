using CuraHMS.DAL.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.Entities
{
    [Table(Name = "Tb_PatientRegistration")]
    public class Tb_PatientRegistrations
    {
        [Identifier]
        public long PatientRegistrationId { get; set; }
        public string Name { get; set; }
        public string ContactNumber { get; set; }
        public string CardNo { get; set; }
        public int PatientType { get; set; }
    }
}
