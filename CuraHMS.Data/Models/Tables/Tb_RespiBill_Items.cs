using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_RespiBill_Items
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RespiBillItemId { get; set; }

        [ForeignKey("Tb_RespiBill")]
        public long RespiBillId { get; set; }

        public long? RespiDataId { get; set; }

        public double Amount { get; set; }
        public double? DiscountAmount { get; set; }
        public double? ReceivedAmount { get; set; }
        public double? DueAmount { get; set; }
        public int? Quantity { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ReceivedDueDate { get; set; }

        // Uncomment and adjust the navigation properties as needed
        // public virtual Tb_RespiBill Tb_RespiBill { get; set; }
        // public virtual Tb_RespiData Tb_RespiData { get; set; }
    }
}
