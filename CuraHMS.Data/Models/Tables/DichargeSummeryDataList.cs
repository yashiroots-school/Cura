using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class DichargeSummeryDataList
    {
        //public static object DataLIstName { get; set; }
        [Key]
        public int DataListId { get; set; }      
        public string DataListName { get; set; }
        public bool? IsActive { get; set; }
    }
    public class DichargeSummeryDataItemList
    {
       // public static object DataListName { get; set; }
        [Key]
        public int DataListItemId { get; set; }
        public int DataListId { get; set; }
        public string DataListItemName { get; set; }
        public bool? IsActive { get; set; }
        [NotMapped]
        public string DataListName { get; set; }
    }
}
