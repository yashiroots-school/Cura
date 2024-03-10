using CuraHMS.Data.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{

    public class Tb_UserLogins //: CommanProperties
    {
        //public Tb_UserLogins()
        //{
        //    CreatedDate = System.DateTime.Now.ToString("dd/MM/yyyy");
        //}
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        public string UserPassword { get; set; }

        public string UserRole { get; set; }

        public string Spare1 { get; set; }
        public string Spare2 { get; set; }
        public string Spare3 { get; set; }

        public string EncrptedInfo { get; set; }
        public string EncrptedInfoFile { get; set; }
        public string LoginUserName { get; set; }
        [ForeignKey("Tb_Staff")]
        public long StaffId { get; set; }
        public Tb_Staff Tb_Staff { get; set; }

        [ForeignKey("Tb_DataListItem")]
        public int DepartmentId { get; set; }
        public Tb_DataListItem Tb_DataListItem { get; set; }

        public string RollIds { get; set; }
        public string IsActive { get; set; }
    }
}
