using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_AmbulanceDataList
    {

        [Key]
        public int AmbulanceListId { get; set; }
        public string AmbulanceListName { get; set; }

        [ForeignKey("Tb_AmbulanceData")]
        public int AmbulanceDataId { get; set; }
        public Tb_AmbulanceData Tb_AmbulanceData { get; set; }

        public Nullable<int> KiloMeter { get; set; }
        public Nullable<int> ChargesPerKM { get; set; }
        public Nullable<decimal> MinimumCharges { get; set; }

    }
}
