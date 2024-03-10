using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Viewmodels
{
    public class BedTransferViewModel
    {
        public List<PatientBedMovementTrackingDTO> BedTransfers { get; set; }
    }

    public class CurrentBedDTO
    {
        public long PatientTrackingId { get; set; }
        public long AdmitPatientBedId { get; set; }
        public bool isInvalidPatient { get; set; }
        public string Building { get; set; }
        public string Room { get; set; }
        public string BedNo { get; set; }
        public string AdmittedOn { get; set; }
    }
}
