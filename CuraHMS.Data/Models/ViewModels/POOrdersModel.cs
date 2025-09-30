using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class POOrdersModel
    {
        
        public long purchaseOrderId { get; set; }
        public string poNo { get; set; }
        public DateTime? poDate { get; set; }
        //public DateTime? deliveryDate { get; set; }

        public string supplierName { get; set; }
    }
    public class DepartmentPOOrdersModel
    {

        public long purchaseOrderId { get; set; }
        public string poNo { get; set; }
        public DateTime? poDate { get; set; }
        //public DateTime? deliveryDate { get; set; }

        public string supplierName { get; set; }
        public string DepartmentName { get; set; }
    }
}
