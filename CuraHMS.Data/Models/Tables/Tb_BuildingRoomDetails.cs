using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_BuildingRoomDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BuildingID { get; set; }

        [DisplayName("RoomCode")]
        [Required]
        public string RoomCode { get; set; }

        [DisplayName("RoomType")]
        [Required]
        public string RoomType { get; set; }

        [DisplayName("RoomCharges")]
        [Required]
        public string RoomCharges { get; set; }

        [DisplayName("AddRoomSetup")]
        [Required]
        public string AddRoomSetup { get; set; }

        [DisplayName("SelectBuildingBlock")]
        [Required]
        public string SelectBuildingBlock { get; set; }

        [DisplayName("SelectFloorNo")]
        [Required]
        public string SelectFloorNo { get; set; }

        [DisplayName("NoofRooms")]
        [Required]
        public string NoofRooms { get; set; }
        [DisplayName("Doctor Charges")]
        [Required]
        public string RoomDoctorCharges { get; set; }

        [DisplayName("Nurshing")]
        [Required]
        public string Nurshing { get; set; }
    }
}
