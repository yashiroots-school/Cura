using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuraHMS.Data.Models.Tables
{

    public class Tb_PurchaseOrderDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PurchaseOrderId { get; set; }
        public string PONo { get; set; }
        public string BillNo { get; set; }
        public DateTime PODate { get; set; }
        public DateTime DeliveryDate { get; set; }

        [ForeignKey("SupplyInformationId")]
        //[ForeignKey("Tb_SupplyInformation")]
        public long SupplyInformationId { get; set; }
        public virtual Tb_SupplyInformation Tb_SupplyInformation { get; set; }

        //public long SupplyInformationId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal GSTAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public long ParentPurchaseOrderId { get; set; }

        //public ICollection<Tb_PurchaseOrderItemDetails> Tb_PurchaseOrderItemDetails { get; set; }

        public List<Tb_PurchaseOrderItemDetails> Tb_PurchaseOrderItemDetails { get; set; }


    }
}
