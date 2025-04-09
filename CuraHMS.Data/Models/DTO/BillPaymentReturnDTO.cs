using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.DTO
{
    public class BillPayment
    {
        public PatientBillDTO patientBill { get; set; }
        public List<BillProductItem> billProductItem { get; set; }
        public BillPayment()
        {
            this.patientBill = new PatientBillDTO();
            this.billProductItem = new List<BillProductItem>();
        }
       
    }
    public class PatientBillDTO
    {
        public long patientRegistrationId { get; set; }
        public string registrationNumber { get; set; }
        public bool? isReturnBill { get; set; } = false;
        public string billNumber { get; set; }
        public long? billId { get; set; }
        public int? storeId { get; set; }
        public int? departmentId { get; set; }
        public bool? isAdvanceAmount { get; set; } = false;
        public decimal? advanceAmount { get; set; }
        public int? doctorId { get; set; }
        public decimal? discountAmount { get; set; } = 0;
        public decimal? receivedAmount { get; set; } = 0;
        public int? paymentMode { get; set; }
        public float? dueAmount { get; set; }
        public string Name { get; set; }
        public string Age { get; set; }
        public string ContactNumber { get; set; }
        public string Sex { get; set; }
        public string Doctor { get; set; }
        public string CardNo { get; set; }
        public string Address { get; set; }
    }

    public class BillProductItem
    {
        public long productId { get; set; }
        public string productName { get; set; }
        public DateTime? expiryDate { get; set; }
        public string batch { get; set; }
        public int? quantity { get; set; }
        public int? saleUnit { get; set; }
        public float? totalAmt { get; set; } = 0;
        public float? totalAmtWithGst { get; set; } = 0;
        public float? gstPercentage { get; set; } = 0;
        public float? gstAmt { get; set; } = 0;
    }
}
