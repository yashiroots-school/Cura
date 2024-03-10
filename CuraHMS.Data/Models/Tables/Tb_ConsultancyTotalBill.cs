using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ConsultancyTotalBill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ConsulTotalBillId { get; set; }


        //[ForeignKey("Tb_ConsultancyBill")]
        //public long ConsultancyBillId { get; set; }
        //public Tb_ConsultancyBill Tb_ConsultancyBill { get; set; }
        public double TotalAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double Discount { get; set; }
        public double PreDue { get; set; }
        public double TotalDue { get; set; }
        public double PreviousDue { get; set; }
        public double ReturnAmount { get; set; }
        public double TotalPayable { get; set; }

        //public virtual Tb_ConsultancyBill Tb_ConsultancyBill { get; set; }
    }
}
