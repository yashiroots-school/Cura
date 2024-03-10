using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_TaxDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TaxDetailsId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        //(IGST 28%GST, IGST 12% GST, IGST 5%GST)

    }
}
