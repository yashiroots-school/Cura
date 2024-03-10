using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ModulAllocation
    {
        [Key]
        public long ModulAllocationId { get; set; }
        public string LoginCredincialNmae { get; set; }
        public string ModulName { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey("Tb_DataList")]
        public int RoleId { get; set; }
         public Tb_DataList Tb_DataList { get; set; }

       // [ForeignKey("Tb_DataList1")]
        public int DepartmentId { get; set; }
        //public Tb_DataList Tb_DataList1 { get; set; }
    }
}
