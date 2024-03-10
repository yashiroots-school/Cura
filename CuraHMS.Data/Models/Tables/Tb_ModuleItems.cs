using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ModuleItems
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ModuleItemId { get; set; }
        [ForeignKey("Tb_Modules")]
        public int ModuleId { get; set; }
        public string ItemName { get; set; }
        public string ItemPath { get; set; }
        public virtual Tb_Modules Tb_Modules { get; set; }
    }
}
