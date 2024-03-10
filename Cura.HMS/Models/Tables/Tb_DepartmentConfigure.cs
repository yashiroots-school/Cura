using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_DepartmentConfigure
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IdNumber { get; set; }
        public string Department { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public string UniqId { get; set; }

        [ForeignKey("Tb_Staff")]
        public long StaffId { get; set; }

        public virtual Tb_Staff Tb_Staff { get; set; }
    
    }
}
