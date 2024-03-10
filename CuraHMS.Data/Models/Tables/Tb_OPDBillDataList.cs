using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_OPDBillDataList
    {

        [Key]
        public int OPDListId { get; set; }
        public string OPDListName { get; set; }

        [ForeignKey("Tb_OPDBillData")]
        public int OPDDataId { get; set; }
        public Tb_OPDBillData Tb_OPDBillData { get; set; }
    }
}
