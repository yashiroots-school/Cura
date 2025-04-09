 using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_LabInvestigation
    {

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Tb_LabInvestigation()
        {
            Tb_LabInvestigationDetails = new HashSet<Tb_LabInvestigationDetails>();
        }

        [Key]
        public long LabInvestigationId { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime Date { get; set; }

        public long? PatientRegistrationId { get; set; }

        public string Doctor { get; set; }

        public string Department { get; set; }

        public int? UserId { get; set; }

        public bool IsActive { get; set; }

        [ForeignKey("Tb_NonPMHPatient")]
        public int? NonPMHPatientId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Tb_LabInvestigationDetails> Tb_LabInvestigationDetails { get; set; }

        public virtual Tb_PatientRegistration Tb_PatientRegistration { get; set; }
        public virtual Tb_NonHospitalPatient Tb_NonPMHPatient { get; set; }
    }
}
