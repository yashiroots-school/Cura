using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ConsultancyBillDataList
    {
        [Key]
        public int ConsultancyListId { get; set; }
        public string ConsultancyListName { get; set; }

        [ForeignKey("Tb_ConsultancyBillData")]
        public int ConsultancyDataId { get; set; }
        public Tb_ConsultancyBillData Tb_ConsultancyBillData { get; set; }
        public decimal? AfterDaysValue {  get; set; }

        //[ForeignKey("DataListItemId")]
        public int? PatiebtType { get; set; }
        //public Tb_DataListItem Tb_DataListItem { get; set; }

        //[ForeignKey("DataListItemId")]
        public int? DepartmentId { get; set; }
        //public Tb_DataListItem Tb_DataListItem1 { get; set; }

        //[ForeignKey("StaffId")]
        public long? DoctorId { get; set; }
        //public Tb_DepartmentConfigure Tb_DepartmentConfigure { get; set; }
        
        public int? NoofDays { get; set; }

    }
}
