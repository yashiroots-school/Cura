using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_InPatientDataList
    {
        [Key]
        public int InPatientDataListID { get; set; }

        public string DataListName { get; set; }
    }
}
