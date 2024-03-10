using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_DataList
    {
        [Key]
        public int DataListId { get; set; }
        public string DataListName { get; set; }

        public ICollection<Tb_DataListItem> Tb_DataListItem { get; set; }
        public ICollection<Tb_AuthorizedUser> Tb_AuthorizedUser { get; set; }
     //   public ICollection<Tb_AuthorizedUser> Tb_AuthorizedUser1 { get; set; }
        public ICollection<Tb_ModulAllocation> Tb_ModulAllocation { get; set; }
       // public ICollection<Tb_ModulAllocation> Tb_ModulAllocation1 { get; set; }
        public ICollection<Tb_Permission> Tb_Permission { get; set; }
        //public ICollection<Tb_Permission> Tb_Permission1 { get; set; }
        //public ICollection<Tb_InvestigationData> Tb_InvestigationData { get; set; }


    }
}
