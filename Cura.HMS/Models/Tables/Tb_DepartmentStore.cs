using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
  public  class Tb_DepartmentStore
    {
        [Key]
        public long DepartmentStoreId { get; set; }
        public string Name { get; set; }
        public int StoreId { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
    }
}
