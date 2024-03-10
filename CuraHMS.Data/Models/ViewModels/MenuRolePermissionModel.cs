using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class MenuRolePermissionModel
    {
        public int RoleId { get; set; }
        public string ModuleName { get; set; }
        public string SubModuleName { get; set; }
        public bool Create { get; set; }
        public bool Edit { get; set; }
        public bool Delete { get; set; }
        public bool View { get; set; }
    }
}
