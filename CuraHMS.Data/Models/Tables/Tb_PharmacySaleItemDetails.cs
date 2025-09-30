using System;
using System.Collections.Generic;
using System.Text;


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CuraHMS.Data.Models.ViewModels;
namespace CuraHMS.Data.Models.Tables
{
    public class Tb_PharmacySaleItemDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PharmacySaleItemId { get; set; }
        [ForeignKey("PharmacySaleId")]
        public long PharmacySaleId { get; set; }
        public Tb_PharmacySaleDetails Tb_PharmacySaleDetails { get; set; }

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
    }
    public class Tb_DepartmentSaleItemDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PharmacySaleItemId { get; set; }
       // [ForeignKey("PharmacySaleId")]
        public long PharmacySaleId { get; set; }
        //public Tb_PharmacySaleDetails Tb_PharmacySaleDetails { get; set; }

        //[ForeignKey("ProductInformationId")]
        public long ProductInformationId { get; set; }
        //public Tb_ProductInformation Tb_ProductInformation { get; set; }

        public string ProductName { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? GST { get; set; }
        public decimal? SGST { get; set; }
        public decimal? CGST { get; set; }
        public decimal? Amount { get; set; }
        public decimal? TaxwithAmount { get; set; }
        public string Batch { get; set; }
        public long DepartmentId {get;set;}
        public long StoreId {get;set;}
    }
}
