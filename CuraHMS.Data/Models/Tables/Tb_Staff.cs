using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Attributes = CuraHMS.DAL.Attributes;

namespace CuraHMS.Data.Models.Tables
{
    [Attributes.Table(Name= "Tb_Staff")]
    public class Tb_Staff
    {
        [Key, Attributes.Identifier]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long StaffId { get; set; }
        public string StaffName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string SurName { get; set; }

        public long? EmployeeId { get; set; }

        [DisplayName("Date Of Joining")]
        public DateTime DateOfJoining { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; }

        [DisplayName("Blood Group")]
        public string BloodGroup { get; set; }

        public string EmailId { get; set; }

        public string Place { get; set; }

        [DisplayName("AdarCard Number")]
        public string AdarCardNumber { get; set; }

        public string DocumentAdarCard { get; set; }

        public string PanCardNumber { get; set; }

        public string DocumentPancard { get; set; }

        public string PassportNumber { get; set; }

        public string DocumentPassport { get; set; }

        public string Department { get; set; }

        public string Designation { get; set; }

        public string Document { get; set; }
        public long EdcationId { get; set; }

        // [ForeignKey("EdcationId")]
        public virtual IEnumerable<Tb_StaffEducation> Educations { get; set; }

        public long WorkExperienceId { get; set; }

        // [ForeignKey("WorkExperienceId")]
        public virtual IEnumerable<Tb_StaffWorkExperience> WorkExperience { get; set; }

        public long DocumentId { get; set; }

        // [ForeignKey("DocumentId")]
        public virtual IEnumerable<Tb_Document> Documents { get; set; }
        //public ICollection<Tb_AuthorizedUser> Tb_AuthorizedUser { get; set; }
        //public ICollection<Tb_Permission> Tb_Permission { get; set; }
        //public ICollection<Tb_UserLogins> Tb_UserLogins { get; set; }
        //public ICollection<Tb_ConsultancyBill> Tb_ConsultancyBill { get; set; }

        public string Image { get; set; }
        public bool isActive { get; set; }

    }
    public class Tb_StaffEducation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public string Qualification { get; set; }
        public string RegNo { get; set; }
        public string Percentage { get; set; }
        public string BoardAndUniversity { get; set; }
        public string Place { get; set; }
        public string Document { get; set; }
        public long StaffId { get; set; }
        [ForeignKey("StaffId")]
        public virtual Tb_Staff staff { get; set; }
    }
    public class Tb_StaffWorkExperience
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public string OrganizationName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Place { get; set; }
        public string Document { get; set; }
        public long StaffId { get; set; }
        [ForeignKey("StaffId")]
        public virtual Tb_Staff staff { get; set; }
    }
    public class Tb_Document
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public string Type { get; set; }
        public string Document { get; set; }
        public long Tb_StaffStaffId { get; set; }
        [ForeignKey("Tb_StaffStaffId")]
        public virtual Tb_Staff staff { get; set; }
    }
}
