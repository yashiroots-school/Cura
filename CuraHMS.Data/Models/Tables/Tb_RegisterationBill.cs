using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_RegisterationBill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RegisterationBillId { get; set; }

        public DateTime BillDate { get; set; }

        public long BillNo { get; set; }

        public long StaffId { get; set; }

        public int DepartmentId { get; set; }
        public long UserId { get; set; }

        //public long ConsulBillDetailId { get; set; }

        public long RegisterationTotalBillId { get; set; }
        public long RegisterationDueId { get; set; }
        public virtual IEnumerable<Tb_RegisterationBillDeatil> Tb_RegisterationBillDeatil { get; set; }
        [ForeignKey("RegisterationTotalBillId")]
        public virtual Tb_RegisterationTotalBill Tb_RegisterationTotalBill { get; set; }
        [ForeignKey("RegisterationDueId")]
        public virtual Tb_RegisterationDue Tb_RegisterationDue { get; set; }
    }
}
