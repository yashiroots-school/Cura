using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_XrayBill_Items
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long XrayBillItemId { get; set; }

        [ForeignKey("Tb_EchoBill")]
        public long XrayBillId { get; set; }

        //[ForeignKey("Tb_EchoBillData")]
        public long? XrayDataId { get; set; }

        public double Amount { get; set; }
        public double DiscountAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedDate { get; set; }
        
        //public virtual Tb_EchoBill Tb_EchoBill { get; set; }
        //public virtual Tb_EchoBillData Tb_EchoData { get; set; }
    }
}
