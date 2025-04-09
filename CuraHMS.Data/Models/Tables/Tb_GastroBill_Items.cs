using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_GastroBill_Items
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long GastroBillItemId { get; set; }

        [ForeignKey("Tb_GastroBill")]
        public long GastroBillId { get; set; }

        public long? GastroDataId { get; set; }

        public double Amount { get; set; }
        public double DiscountAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedDate { get; set; }

        //public virtual Tb_GastroBill Tb_GastroBill { get; set; }
        //public virtual Tb_GastroData Tb_GastroData { get; set; }
    }

}
