using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models.Tables
{
    public class Tb_DataListItem
    {
        [Key]
        public int DataListItemId { get; set; }
        public string DataListItem { get; set; }

        [ForeignKey("Tb_DataList")]
        public int DataListId { get; set; }
        public Tb_DataList Tb_DataList { get; set; }

    }
}
