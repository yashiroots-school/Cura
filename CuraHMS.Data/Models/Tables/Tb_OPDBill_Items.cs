using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_OPDBill_Items
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long OPDBillItemId { get; set; }

        [ForeignKey("Tb_EchoBill")]
        public long OPDBillId { get; set; }

        //[ForeignKey("Tb_EchoBillData")]
        public long? OPDDataId { get; set; }

        public double Amount { get; set; }

        //public virtual Tb_EchoBill Tb_EchoBill { get; set; }
        //public virtual Tb_EchoBillData Tb_EchoData { get; set; }
    }
}