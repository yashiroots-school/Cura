using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_PhysiotherapyBillData
    {
        [Key]
        public int PhysiotherapyDataId { get; set; }
        public string PhysiotherapyDataName { get; set; }
    }
}
