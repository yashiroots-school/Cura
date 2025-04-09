using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_LabBillItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LabBillItemId { get; set; }
        [ForeignKey("Tb_LabBills")]
        public long LabBillId { get; set; }
        public int TestId { get; set; }
        public double TestAmount { get; set; }
        public bool? IsGeneralTest { get; set; }
        public Nullable<int> Quantity { get; set; }
        public double DiscountAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public DateTime? CreatedDate { get; set; }
    }


}
