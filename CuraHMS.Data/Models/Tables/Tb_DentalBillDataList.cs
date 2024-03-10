using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_DentalBillDataList
    {
        [Key]
        public int DentalListId { get; set; }
        public string DentalListName { get; set; }

        [ForeignKey("Tb_DentalBillData")]
        public int DentalDataId { get; set; }
        public Tb_DentalBillData Tb_DentalBillData { get; set; }

    }
}
