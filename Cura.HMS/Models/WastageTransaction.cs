using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cura.HMS.Models
{
    public class WastageTransaction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WastageId { get; set; }
        public int StoreId { get; set; }
        public int WastageQty { get; set; }
        public DateTime WastageDate { get; set; }
        public string CreatedBy { get; set; }
        public int PoItemId { get; set; }
        public int StockId { get; set; }
        public string ReasonOfWastage { get; set; }
    }
}
