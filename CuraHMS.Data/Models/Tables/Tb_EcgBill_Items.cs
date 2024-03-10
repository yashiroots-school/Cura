using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_EcgBill_Items
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long EcgBillItemId { get; set; }

        [ForeignKey("Tb_EchoBill")]
        public long EcgBillId { get; set; }

        //[ForeignKey("Tb_EchoBillData")]
        public long? EcgDataId { get; set; }

        public double Amount { get; set; }

        //public virtual Tb_EchoBill Tb_EchoBill { get; set; }
        //public virtual Tb_EchoBillData Tb_EchoData { get; set; }
    }
}