using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_DataListItem
    {
        [Key]
        public int DataListItemId { get; set; }
        public string DataListItem { get; set; }

        [ForeignKey("Tb_DataList")]
        public int DataListId { get; set; }
        public Tb_DataList Tb_DataList { get; set; }
        public ICollection<Tb_UserLogins> Tb_UserLogins { get; set; }
        //public ICollection<Tb_ConsultancyBill> Tb_ConsultancyBill { get; set; }

    }
    public class BillNameCode
    {
        [Key]
        public int Id { get; set; }
        public string BillCode { get; set; }
        public string BillName { get; set; }
        public bool IsActive { get; set; }
    }
}
