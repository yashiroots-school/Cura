using CuraHMS.Data.Models.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.DTO
{

    public class CommonBillDataDTO
    {
        public List<CommonBillDataEdit> CommonBillData { get; set; }
        public List<PatientVisitToken> PatientVisitToken { get; set; }
        public PatientDetailsCommonBill PatientDetails { get; set; }
        public CommonBillDataDTO()
        {
            this.CommonBillData = new List<CommonBillDataEdit>();
            this.PatientVisitToken = new List<PatientVisitToken>();
            this.PatientDetails = new PatientDetailsCommonBill();
        }
    }
    public class CommonBillDataEdit
    {
        public long SrNo { get; set; }
        public long Id { get; set; }
        public long PatientId { get; set; }
        public string BillNo { get; set; }
        public string ItemName { get; set; }
        public long Qty { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long PharmacySaleId { get; set; }
        public string PatientName { get; set; }
        public float? ReceivedAmount { get; set; } = 0;
        public float? TotalAmount { get; set; } = 0;
        public float? DueAmount { get; set; } = 0;
        public float? DiscountAmount { get; set; } = 0;
        public float? GrandTotal { get; set; } = 0;
        public string BillDate
        {
            get
            {
                return CreatedDate.HasValue ? CreatedDate.GetValueOrDefault().ToShortDateString() : "";
            }
        }

        public BillingItemEnum BillingItemEnum;
        public string billItem
        {
            get
            {
                return BillingItemEnum.ToString();
            }
        }
        public long? visitNumber { get; set; }
    }

    public class PatientVisitToken
    {
        public int Id { get; set; }
        public string TokenNo { get; set; }
    }

    public class PatientDetailsCommonBill
    {
        public string Name { get; set; }
        public float? AdvanceAmount { get; set; } = 0;
        public string CardNo { get; set; }
        public string PatientType { get; set; }
        public long PatientRegistrationId { get; set; }
    }

    public class PostCommonBillDTO
    {
        public long patientRegistrationId { get; set; }
        public bool? isAdvanceCheck { get; set; }
        public float? advanceAmount { get; set; }
        public List<PostCommonBillData> billItem { get; set; }
        public int? paymentMode { get; set; }
        public string TransactionNo { get; set; }
        public string BankName { get; set; } 
        public string PayeeName { get; set; }
        public DateTime? TransactionDate { get; set; }
        public decimal? TransactionAmount { get; set; }
        public PostCommonBillDTO()
        {
            this.billItem = new List<PostCommonBillData>();
        }
        public long visitId { get; set; }
    }

    public class PostCommonBillData
    {
        public long ID { get; set; }
        public int OrderId { get; set; }
        public long PatinetRegistrationId { get; set; }
        public string billType { get; set; }
        public float? discountAmount { get; set; }
        public float? dueamount { get; set; }
        public float? receiveAmount { get; set; }
        public float? totalAmount { get; set; }
    }
}
