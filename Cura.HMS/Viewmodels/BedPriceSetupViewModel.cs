using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CuraHMS.Data.Models.Tables;

namespace Cura.HMS.Viewmodels
{
    public class BedPriceSetupViewModel
    {
        public List<string> RoomTypes { get; set; }
        public string RoomType { get; set; }
        public decimal Cost { get; set; }
        public List<Tb_BedPriceSetup> Data { get; set; }
        public string successMsg { get; set; }
        public string errorMsg { get; set; }

        public BedPriceSetupViewModel()
        {
            this.RoomTypes = new List<string>();
            this.Data = new List<Tb_BedPriceSetup>();
        }
    }
}
