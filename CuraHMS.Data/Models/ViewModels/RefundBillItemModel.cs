using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class Tb_RefundBill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RefundBillId { get; set; }

        [Required]
        public string RefundBillNo { get; set; }

        public long BillId { get; set; }

        public long PatientRegistrationId { get; set; }

        public long HospitalVisitId { get; set; }

        public int? ConsultancyBillDataId { get; set; }

        public DateTime? BillDate { get; set; }

        [Required]
        public string BillNo { get; set; } 

        [Required]
        public string BillCode { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal RefundAmount { get; set; }

        [Required]
        public string PaymentMode { get; set; }

        public int RefundBy { get; set; }

        public DateTime RefundDate { get; set; } = DateTime.Now;

       

        [Required]
        public string SettledBy { get; set; }

        public string TransactionNo { get; set; }

        public string BankName { get; set; }

        public string PayeeName { get; set; }
        public string CardNo { get; set; }

        public DateTime? TransactionDate { get; set; }

        public decimal TransactionAmount { get; set; }

        public List<Tb_RefundBill_Items> Tb_RefundBill_Items { get; set; }
    }

    public class Tb_RefundBill_View
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long BillItemId { get; set; }

        public long RefundBillId { get; set; }

        public long DataId { get; set; }

        public decimal Amount { get; set; }

        public int Quantity { get; set; } = 1;

        public decimal ReceivedAmount { get; set; }

        public decimal RefundAmount { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime RefundDate { get; set; } = DateTime.Now;

        [ForeignKey("RefundBillId")]
        public Tb_RefundBill RefundBill { get; set; }
        public long? id { get; set; }
        public long? PatientRegistrationId { get; set; }
        public string PatientName { get; set; }
        public string CardNo { get; set; }
        public string RefundBillNo { get; set; }
        public string BillNo { get; set; }
        public string CreatedBy { get; set; }

      



    }

    public class Tb_RefundBill_Items
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long BillItemId { get; set; }

        public long RefundBillId { get; set; }

        public long DataId { get; set; }

        public decimal Amount { get; set; }

        public int Quantity { get; set; } = 1;

        public decimal ReceivedAmount { get; set; }

        public decimal RefundAmount { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime RefundDate { get; set; } = DateTime.Now;

        [ForeignKey("RefundBillId")]
        public Tb_RefundBill RefundBill { get; set; }
        





    }

}
