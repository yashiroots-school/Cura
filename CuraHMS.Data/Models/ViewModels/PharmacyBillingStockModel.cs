using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class PharmacyBillingStockModel:StockModel
    {
        public PharmacySaleItem PharmacySaleItemDetails { get; set; }
        public string BillingExpiryDate { get; set; }
    }
}
