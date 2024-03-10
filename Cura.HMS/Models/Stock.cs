using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class Stock
    {
        public long stockId { get; set; }
        public string productName { get; set; }
        public string batchDes { get; set; }
        public int BatchStock { get; set; }
        public DateTime expiryDate { get; set; }
        
        public int currentStock { get; set; }
        public string stockPosition { get; set; }
        public int mPM_PHARMACY_Store { get; set; }
        public string mPM_PHARMACY_Position { get; set; }
        public int mPM_HOSPITAL_PHARMACY_Store { get; set; }
        public string mPM_HOSPITAL_PHARMACY_Position { get; set; }
    }
}
