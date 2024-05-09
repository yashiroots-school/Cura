using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_AmbulanceBill_Items
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long AmbulanceBillItemId { get; set; }

        [ForeignKey("Tb_AmbulanceBill")]
        public long AmbulanceBillId { get; set; }

        //[ForeignKey("Tb_EchoBillData")]
        public long? AmbulanceDataId { get; set; }

        public double Amount { get; set; }
        public double DiscountAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
