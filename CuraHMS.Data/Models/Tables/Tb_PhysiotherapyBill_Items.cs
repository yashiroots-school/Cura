using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_PhysiotherapyBill_Items
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PhysiotherapyBillItemId { get; set; }

        [ForeignKey("Tb_EchoBill")]
        public long PhysiotherapyBillId { get; set; }

        //[ForeignKey("Tb_EchoBillData")]
        public long? PhysiotherapyDataId { get; set; }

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