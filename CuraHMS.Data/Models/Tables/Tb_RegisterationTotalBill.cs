using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_RegisterationTotalBill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RegisterationTotalBillId { get; set; }


        //[ForeignKey("Tb_ConsultancyBill")]
        //public long ConsultancyBillId { get; set; }
        //public Tb_ConsultancyBill Tb_ConsultancyBill { get; set; }
        public double TotalAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double Discount { get; set; }
        public double PreDue { get; set; }
        public double TotalDue { get; set; }
        public double PreviousDue { get; set; }
        public virtual Tb_RegisterationBill Tb_RegisterationBill { get; set; }
    }
}
