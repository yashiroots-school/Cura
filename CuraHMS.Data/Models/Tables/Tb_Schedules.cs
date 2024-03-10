using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_Schedules
    {
        [Key]
        public int SchedueId { get; set; }
        public string Schedule { get; set; }
    }
}
