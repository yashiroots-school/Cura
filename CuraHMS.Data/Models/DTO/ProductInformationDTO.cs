using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.DTO
{
    public class  ProductInformationDTO 
    {
        public long ProductInformationId { get; set; }
        public string Color { get; set; }
        public string ProductName { get; set; }
        public int? StoreId { get; set; }
    }
}
