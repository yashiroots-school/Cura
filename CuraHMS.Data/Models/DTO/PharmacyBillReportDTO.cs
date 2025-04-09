using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.DTO
{
     public class PharmacyBillReportDTO
    {
        public PharmacyPatientDetails pharmacyDetails { get; set; }
        public List<PharmacyPatientProducts> ProductBill { get; set; }
        public List<PharmacyPatientProductsReturn> ProductReturnBill { get; set; }
        public float saleTotal { get; set; } = 0;
        public float returnotal { get; set; } = 0;
        public PharmacyBillReportDTO()
        {
            this.pharmacyDetails = new PharmacyPatientDetails();
            this.ProductBill = new List<PharmacyPatientProducts>();
            this.ProductReturnBill = new List<PharmacyPatientProductsReturn>();
        }

        public string saleTotalString
        {
            get
            {
                return saleTotal.ToString("0.00");
            }
        }
        public string returnotalString
        {
            get
            {
                return returnotal.ToString("0.00");
            }
        }
    }

    public class PharmacyPatientDetails
    {
        public string PatientName { get; set; }
        public string BillNo { get; set; }
        public long PatientRegistrationId { get; set; }
        public string ContactNumber { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string Doctor { get; set; }
        public string Dept { get; set; }
        public float? TotalAmount { get; set; } = 0;
        public float? ReturnItemTotalAmount { get; set; } = 0;
        public float? NetPayable { get; set; } = 0;
        public string PatientType { get; set; }
        public string UserName { get; set; }
        public string dept { get; set; }
        public string AmountInWords { get; set; }
        public string UHID { get; set; } = string.Empty;
        public string TotalAmountString
        {
            get
            {
                return TotalAmount?.ToString("0.00");
            }
        }
        public string ReturnItemTotalAmountString
        {
            get
            {
                return ReturnItemTotalAmount?.ToString("0.00");
            }
        }
        public string NetPayableString
        {
            get
            {
                return NetPayable?.ToString("0.00");
            }
        }
    }

    public class PharmacyPatientProducts
    {
        public string ProductName { get; set; }
        public string HSNCode { get; set; }
        public float? DiscountAmount { get; set; }
        public int? Quantity { get; set; } = 0;
        public float SalePrice { get; set; } = 0;
        public float Amount { get; set; } = 0;
        public DateTime? ExpiryDate { get; set; }
        public string ExpiryString
        {
            get
            {
                return ExpiryDate.HasValue ? ExpiryDate.GetValueOrDefault().ToString("MM-yy") : "";
            }
        }
        public string SalePriceString
        {
            get
            {
                return SalePrice.ToString("N");
            }
        }
        public string AmountString
        {
            get
            {
                return Amount.ToString("N");
            }
        }

    }

    public class PharmacyPatientProductsReturn
    {
        public string ProductName { get; set; }
        public string HSNCode { get; set; }
        public float? DiscountAmount { get; set; }
        public int? Quantity { get; set; }
        public float SalePrice { get; set; } = 0;
        public float Amount { get; set; } = 0;
        public DateTime? ExpiryDate { get; set; }
        public string ReturnItemNo { get; set; }

        public string SalePriceString
        {
            get
            {
                return SalePrice.ToString("N");
            }
        }
        public string AmountString
        {
            get
            {
                return Amount.ToString("N");
            }
        }
        public string ExpiryString
        {
            get
            {
                return ExpiryDate.HasValue ? ExpiryDate.GetValueOrDefault().ToString("dd/MM/yyyy") : "";
            }
        }
    }
}
