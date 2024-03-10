using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models
{
   public class BedTransferModelDto
    {
        [Key]
        public int Id { get; set; }
        public string BedID { get; set; }
        public int PatientRegistrationId { get; set; }
        public DateTime AdmittedOn { get; set; }
        public DateTime? DischargedOn { get; set; }
        public decimal? Cost { get; set; }
    }
}
