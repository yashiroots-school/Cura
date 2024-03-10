using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models.Tables
{
    public class Tb_Staff
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long StaffId { get; set; }
        public string StaffName { get; set; }
        public string PhoneNumber { get; set; }

        public ICollection<Tb_AuthorizedUser> Tb_AuthorizedUser { get; set; }
        public ICollection<Tb_Permission> Tb_Permission { get; set; }
        
    }
}
