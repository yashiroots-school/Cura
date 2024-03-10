using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class UserRolesModel
    {
        public long? StaffId { get; set; }
        public string StaffName { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string UserName { get; set; }
        public string UserPassword { get; set; }
        public string Roles { get; set; }
        public string RoleId { get; set; }
        public bool IsActive { get; set; }
    }
}
