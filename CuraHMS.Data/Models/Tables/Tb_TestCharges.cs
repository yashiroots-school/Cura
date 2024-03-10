using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
   public class Tb_TestCharges
    {
        [Key]
        public int Id { get; set; }
        public int InvestigationListId { get; set; }
        public decimal Charges { get; set; }
    }
    
}
