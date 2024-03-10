using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_NonPMHPatient
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NonPMHPatientId { get; set; }
        public DateTime Date { get; set; }
        public string Name { get; set; }
        public string Age { get; set; }
        public string ContactNumber { get; set; }
        public string Sex { get; set; }
        public string Doctor { get; set; }
    }
}
