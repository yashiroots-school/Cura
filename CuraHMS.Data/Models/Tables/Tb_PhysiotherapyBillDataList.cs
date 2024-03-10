using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_PhysiotherapyBillDataList
    {

        [Key]
        public int PhysiotherapyListId { get; set; }
        public string PhysiotherapyListName { get; set; }

        [ForeignKey("Tb_PhysiotherapyBillData")]
        public int PhysiotherapyDataId { get; set; }
        public Tb_PhysiotherapyBillData Tb_PhysiotherapyBillData { get; set; }
    }
}
