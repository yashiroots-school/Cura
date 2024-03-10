using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_OPDBillData
    {
        [Key]
        public int OPDDataId { get; set; }
        public string OPDDataName { get; set; }
    }
}
