using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_AmbulanceData
    {
        [Key]
        public int AmbulanceDataId { get; set; }
        public string AmbulanceDataName { get; set; }
    }
}
