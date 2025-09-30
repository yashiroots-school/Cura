using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class StoresModel
    {
        public long? PurchaseOrderItemId { get; set; }
        public long StockId { get; set; }
        public string ProductName { get; set; }
        public int BatchStock { get; set; }
        public string BatchDes { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public int? CurrentStock { get; set; }
        public string StockPosition { get; set; }

        public string Store_1_Position { get; set; }
        public int Store_1_Stock { get; set; }

        public string Store_2_Position { get; set; }
        public int Store_2_Stock { get; set; }
        public long ProductInformationId { get; set; }
        public string BatchNo { get; set; }
    }
    public class DepartmentStoresModel
    {
        public long? PurchaseOrderItemId { get; set; }
        public long StockId { get; set; }
        public string ProductName { get; set; }
        public int BatchStock { get; set; }
        public string BatchDes { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public int? CurrentStock { get; set; }
        public string StockPosition { get; set; }

        public string Store_1_Position { get; set; }
        public int Store_1_Stock { get; set; }

        public string Store_2_Position { get; set; }
        public int Store_2_Stock { get; set; }
        public long ProductInformationId { get; set; }
        public string BatchNo { get; set; }
        public long DepartmentId { get; set; }  
        public string DepartmentName { get; set; }  
        public long? StoreId { get; set; }  

    }
}
