using System;
using System.Collections.Generic;
using System.Text;

using System.Collections.Generic;

namespace CuraHMS.Data.Models.ViewModels
{
    public class ENTBillItemModel
    {
        public long ENTBillId { get; set; }
        public long PatientRegistrationId { get; set; }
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
        public List<ENTBillItemsList> ENTBillItems { get; set; }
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

    public class ENTBillItemsList
    {
        public long ENTBillItemId { get; set; }
        public long ENTBillId { get; set; }
        public long ENTDataId { get; set; }
        public double Amount { get; set; }
        public double ReceivedAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double DueAmount { get; set; }
        public int Quantity { get; set; }
    }
}

