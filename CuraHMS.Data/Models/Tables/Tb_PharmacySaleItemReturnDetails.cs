using System;
using System.Collections.Generic;
using System.Text;


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CuraHMS.Data.Models.Tables
{
    
    public class Tb_PharmacySaleItemReturnDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PharmacySaleItemReturnId { get; set; }
        [ForeignKey("PharmacySaleReturnId")]
        public long PharmacySaleReturnId { get; set; }
        public Tb_PharmacySaleReturnDetails Tb_PharmacySaleReturnDetails { get; set; }

        [ForeignKey("ProductInformationId")]
        public long ProductInformationId { get; set; }
        public Tb_ProductInformation Tb_ProductInformation { get; set; }

        public string ProductName { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? GST { get; set; }
        public decimal? SGST { get; set; }
        public decimal? CGST { get; set; }
        public decimal? Amount { get; set; }
        public decimal? TaxwithAmount { get; set; }
        public string Batch { get; set; }
        public string ReturnItemNo { get; set; }
    }
    public class Tb_DepartmentSaleItemReturnDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PharmacySaleItemReturnId { get; set; }
       // [ForeignKey("PharmacySaleReturnId")]
        public long PharmacySaleReturnId { get; set; }
       // public Tb_PharmacySaleReturnDetails Tb_PharmacySaleReturnDetails { get; set; }

       // [ForeignKey("ProductInformationId")]
        public long ProductInformationId { get; set; }
       // public Tb_ProductInformation Tb_ProductInformation { get; set; }

        public string ProductName { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? GST { get; set; }
        public decimal? SGST { get; set; }
        public decimal? CGST { get; set; }
        public decimal? Amount { get; set; }
        public decimal? TaxwithAmount { get; set; }
        public string Batch { get; set; }
        public string ReturnItemNo { get; set; }
    }
}
