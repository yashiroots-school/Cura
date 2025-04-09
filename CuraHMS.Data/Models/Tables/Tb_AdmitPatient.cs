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

    
        [Table("Tb_SurgeryUpdate")]
        public class Tb_SurgeryUpdate
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public long SurgeryId { get; set; }

            [Required]
            public long IpNo { get; set; }
            [Required]
            public DateTime SurgeryDate { get; set; }

            [Required]
            public TimeSpan SurgeryTime { get; set; }
        [ForeignKey("Tb_DataListItem")]
        public int? DepartmentId { get; set; }
        [ForeignKey("Tb_Staff")]
        public long? DoctorId { get; set; }
        public int? Delivery { get; set; }
            public string PostOperationDiagnosis { get; set; }
            public string Para { get; set; }
            public string PeriodOfGestation { get; set; }
            public string NameofAnesthetist { get; set; }
            public string FirstAssistant { get; set; }
            public string SecondAssistant { get; set; }
            public string Presentation { get; set; }
            public TimeSpan? PresentationTime { get; set; }
            public string Sex { get; set; }

            [Required]
            public string ConductedBy { get; set; }

            [Required]
            public string Remarks { get; set; }

            [Required]
            public string OperationNotes { get; set; }

            public string Surgery { get; set; }
            public string PostofRecovery { get; set; }
            public int? PostofSurgery { get; set; }
            public string CreatedBy { get; set; }
            public decimal? Weight { get; set; }

        [Required]
            public DateTime? CreatedDate { get; set; }

            public string EditedBy { get; set; }

            [Required]
            public DateTime? EditedDate { get; set; }
        public long? PatientRegistrationId { get; set; }
        public virtual Tb_PatientRegistration Tb_PatientRegistration { get; set; }
    }
}

