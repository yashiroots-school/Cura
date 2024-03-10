using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_RoomAndBedSetup
    {
        [Key]
        public long Id { get; set; }
        public string BuildingBlockName { get; set; }
        public string FloorNo { get; set; }
        public string RoomNo { get; set; }
        public string RoomType { get; set; }
        public string RoomCode { get; set; }
        public string NoofBeds { get; set; }

    }
}
