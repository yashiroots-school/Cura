using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_HospitalBed
    {
        [Key]
        public long Id { get; set; }
        public string RoomCode { get; set; }
        public string NoOfBeds { get; set; }
        public string BedNo { get; set; }
        public string BedCode { get; set; }
        public string RoomNoBedId { get; set; }
        public string BuildingBlockName { get; set; }
        public string FloorNo { get; set; }
        public string RoomNo { get; set; }
        public string RoomType { get; set; }
        public bool Active { get; set; }
    }
}
