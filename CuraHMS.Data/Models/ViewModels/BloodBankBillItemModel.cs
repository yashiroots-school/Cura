using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class BloodBankBillItemModel
    {
        public int BloodBankBillId { get; set; }
        public int PatientRegistrationId { get; set; }
        public string PatientName { get; set; }
        public string CardNo { get; set; }
        public string Age { get; set; }
        public string Sex { get; set; }
        public string Address { get; set; }
        public string Company { get; set; }
        public string Insurance { get; set; }
        public int PolicyNumber { get; set; }
        public double TotalAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double GrandTotal { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public List<BloodBankBillItemsList> BloodBankBillItems { get; set; }
        public AdvanceSummary AdvanceSummary { get; set; }
        public bool InPatient { get; set; }
        public int DepartmentId { get; set; }
        public bool IsAdvancePayment { get; set; }
        public string PaymentMode { get; set; }

        public bool NonHospiatalPatient { get; set; }
        public string PhoneNumber { get; set; }
        public string Doctor { get; set; }
        public string PatientCategory { get; set; }


    }
    public class BloodBankBillItemsList
    {
        public bool? refundItem { get; set; }
        public int BloodBankBillItemId { get; set; }
        public int BloodBankBillId { get; set; }
        public int BloodBankDataId { get; set; }
        public int Amount { get; set; }
        public double DiscountAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DueAmount { get; set; }
        public int Quantity { get; set; }


    }
}
