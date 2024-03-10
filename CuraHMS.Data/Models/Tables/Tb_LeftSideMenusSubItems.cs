using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_LeftSideMenusSubItems
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LeftSideMenusSubItemsId { get; set; }
        [ForeignKey("Tb_LeftMenus")]
        public int LeftMenuId { get; set; }
        public string SubItemName { get; set; }
        public string Path { get; set; }
        public virtual Tb_LeftMenus Tb_LeftMenus { get; set; }

    }
}
