using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_DayChargeConfiguration
    {
        [Key]
        public int DayChargeConfigurationID { get; set; }
        public string ChargeName { get; set; }
        public decimal RatePercentage { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string Hours { get; set; }        
        public string RoomType { get; set; }
        
    }
}
