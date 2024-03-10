using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_RolePermissions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RolePermissionId { get; set; }
        public int RoleId { get; set; }
        public int DashboardId { get; set; }
        public int ModuleId { get; set; }
        public int SubModuleId { get; set; }
        public int MenuId { get; set; }
        public int SubMenuId { get; set; }
        public bool Create { get; set; }
        public bool View { get; set; }
        public bool Edit { get; set; }
        public bool Delete { get; set; }
    }
}
