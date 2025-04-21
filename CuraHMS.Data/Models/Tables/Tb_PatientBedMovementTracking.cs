using System;
using System.ComponentModel.DataAnnotations;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_PatientBedMovementTracking
    {
        [Key]
        public long Id { get; set; }

        //[ForeignKey("Tb_HospitalBed")]
        public long BedID { get; set; }

        //[ForeignKey("Tb_PatientRegistration")]
        public long PatientRegistrationId { get; set; }

        public DateTime? AdmittedOn { get; set; }

        public DateTime? DischargedOn { get; set; }
        public DateTime? TransferOn { get; set; }
        
        public decimal? Cost { get; set; }
        public decimal? RoomDoctorCharges { get; set; }
        public decimal? Nurshing { get; set; }

        public Tb_HospitalBed Bed { get; set; }

        public Tb_PatientRegistration Registration { get; set; }
    }
}
