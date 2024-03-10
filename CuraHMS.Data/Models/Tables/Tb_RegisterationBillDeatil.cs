using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_RegisterationBillDeatil
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ConsulBillDetailId { get; set; }


        //[ForeignKey("Tb_ConsultancyBill")]
        //public long ConsultancyBillId { get; set; }
        //public Tb_ConsultancyBill Tb_ConsultancyBill { get; set; }

        //[ForeignKey("Tb_ConsultancyBillData")]
        //public int ConsultancyDataId { get; set; }
        // public Tb_ConsultancyBillData Tb_ConsultancyBillData { get; set; }
        public string ConsultancyDataName { get; set; }
        public string ConsultancyListName { get; set; }
        public long RegistrationBillId { get; set; }
        //[ForeignKey("RegistrationBillId")]
        //public virtual Tb_RegisterationBill Tb_ConsultancyBill { get; set; }


    }
}
