using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.DTO
{
    public class PatientBillDto
    {
        public string BillNo { get; set; }
        public long? PharmacySaleId { get; set; }
        public long? PatientRegistrationId { get; set; }
    }
}
