using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_AdmitPatient
    {
        [Key]
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string IDBINumber { get; set; }
        public string BedNo { get; set; }
        public string SelectBed { get; set; }
        public string RoomType { get; set; }
        public string RoomNo { get; set; }

        [ForeignKey("Tb_DataListItem")]
        public int? DepartmentId { get; set; }
        [ForeignKey("Tb_Staff")]
        public long? DoctorId { get; set; }

        public virtual Tb_Staff Tb_Staff { get; set; }
        public virtual Tb_DataListItem Tb_DataListItem { get; set; }

        [ForeignKey("Tb_PatientRegistration")]
        public long? PatientRegistrationId { get; set; }
        public virtual Tb_PatientRegistration Tb_PatientRegistration { get; set; }

        public string Language { get; set; }
        public bool? isActive { get; set; }
        public string DeleteReason { get; set; }

    }
}
