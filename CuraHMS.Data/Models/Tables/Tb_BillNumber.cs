using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_BillNumber
    {
        [Key]
        public int Id { get; set; }
        public long BillNumber { get; set; }

    }
}
