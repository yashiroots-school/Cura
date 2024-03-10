using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_BedPriceSetup
    {
        [Key]
        public int BedPriceSetupID { get; set; }
        public string RoomType { get; set; }
        public decimal Cost { get; set; }
    }
}
