using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_DentalBillData
    {
        [Key]
        public int DentalDataId { get; set; }
        public string DentalDataName { get; set; }

    }
}
