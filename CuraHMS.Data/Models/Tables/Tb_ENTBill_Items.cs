using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ENTBill_Items
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ENTBillItemId { get; set; }

        [ForeignKey("Tb_ENTBill")]
        public long ENTBillId { get; set; }

        //[ForeignKey("Tb_ENTData")]
        public long? ENTDataId { get; set; }

        public double Amount { get; set; }

        public double? DiscountAmount { get; set; }

        public double? ReceivedAmount { get; set; }

        public double DueAmount { get; set; }

        public int Quantity { get; set; }

        public DateTime CreatedDate { get; set; }

        // Navigation properties can be uncommented as needed
        // public virtual Tb_ENTBill Tb_ENTBill { get; set; }
        // public virtual Tb_ENTData Tb_ENTData { get; set; }
    }
}
