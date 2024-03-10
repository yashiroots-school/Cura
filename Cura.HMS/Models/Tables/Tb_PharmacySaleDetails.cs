using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models.Tables
{
    public class Tb_PharmacySaleDetails
    {

        public class PharmacySaleDetails
        {
            public long PharmacySaleId { get; set; }
            public string PatientRegistrationId { get; set; }
            
        }
    }
}
