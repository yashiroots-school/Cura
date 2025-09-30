using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_StoreDataList
    {
        [Key]
        public int StoreId { get; set; }
        public string StoreDataName { get; set; }
    }
    public class DepartmentStore
    {
        [Key]
        public long DepartmentStoreId { get; set; }
        public string DepartmentStoreName { get; set; }
        public long DepartmentId { get; set; }
        public bool IsActive { get; set; }
    }
}
