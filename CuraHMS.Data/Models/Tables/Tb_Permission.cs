using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_Permission
    {
        [Key]
        public long PermissionId { get; set; }
        public string Add { get; set; }
        public string Edit { get; set; }
        public string Delete { get; set; }
        public string View { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey("Tb_DataList")]
        public int RoleId { get; set; }
        public Tb_DataList Tb_DataList { get; set; }

       // [ForeignKey("Tb_DataList1")]
        public int DepartmentId { get; set; }
       // public Tb_DataList Tb_DataList1 { get; set; }

        [ForeignKey("Tb_Staff")]
        public long StaffId { get; set; }
        public Tb_Staff Tb_Staff { get; set; }

    }
}
