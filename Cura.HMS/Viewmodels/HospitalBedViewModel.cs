using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CuraHMS.Data.Models.Tables;

namespace Cura.HMS.Viewmodels
{
    public class HospitalBedViewModel
    {
        public List<Tb_HospitalBed> Beds { get; set; }
        public int AvailableBedCount { get; set; }
        public int OccupiedBedCount { get; set; }
        public List<string> RoomTypes { get; set; }
        public bool IsTopMenu { get; set; }
    }
}
