using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class StaffAttendance
    {
        public long StaffId { get; set; }
        public string StaffName { get; set; }
        public string UniqId { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public DateTime DateOfJoining { get; set; }
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }
        public string LeaveType { get; set; }
    }
    public class Tb_ShiftMaster
    {
        public long ShiftId { get; set; }
        public string ShiftName { get; set; }
        public TimeSpan ShiftInTime { get; set; }
        public TimeSpan ShiftOutTime { get; set; }
        public bool? IsActive { get; set; }

    }
    public class MarksAtteandancePage 
    {
    public virtual List<StaffAttendance> StaffAttendances { get; set; }
        public virtual List<Tb_ShiftMaster> ShiftMasters { get; set; }
        public DateTime AttendanceDate { get; set; }
        public long ShiftId { get; set; }
    } 
}



