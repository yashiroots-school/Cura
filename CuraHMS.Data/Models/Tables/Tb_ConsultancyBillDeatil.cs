using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ConsultancyBillDeatil
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ConsulBillDetailId { get; set; }
        public string ConsultancyDataName { get; set; }
        public string ConsultancyListName { get; set; }
        public long ConsulBillId { get; set; }
    }
}
