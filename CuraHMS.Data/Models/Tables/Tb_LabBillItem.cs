using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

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
    }


}
