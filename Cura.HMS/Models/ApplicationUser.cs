using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string UserPassword { get; set; }

        [ForeignKey("Tb_Staff")]
        public long? StaffId { get; set; }

        [ForeignKey("Tb_DataListItem")]
        public int? DepartmentId { get; set; }

        public bool IsActive { get; set; }

        public virtual Tb_Staff Tb_Staff { get; set; }
        public virtual Tb_DataListItem Tb_DataListItem { get; set; }

    }
}
