using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_ProductInformation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ProductInformationId { get; set; }

        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string HNSCode { get; set; }
        public string Tax { get; set; }
        public string Sgst { get; set; }
        public string Cgst { get; set; }
        public string Igst { get; set; }
        public bool IsTaxinclusive { get; set; }
        public string FullName { get; set; }
        public string Division { get; set; }
        public string Supplier { get; set; }
        public string UnitDesc { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string ProductType { get; set; }
        public string ScheduleCode { get; set; }
        public int? ScheduleId { get; set; }
        public string ScheduleType { get; set; }
        public string HSNCode { get; set; }
        public string BarCode { get; set; }
        public string CheckCostInReturn { get; set; }
        public bool? IsTopProduct { get; set; }
        public string LooseQtyAsNewBatch { get; set; }
        public string ProductTpeforTheProduction { get; set; }
        public string AllowSlabBilling { get; set; }
        public string BarCodeDesignDisplayCaption { get; set; }
        public string IndentProductGroup { get; set; }
        public bool? IsMultiBatch { get; set; }
        public string MaintainSingleBatch { get; set; }
        public decimal? MarkUpRate1 { get; set; }
        public decimal? MarkDownRate1 { get; set; }
        public decimal? MarkUpRate2 { get; set; }
        public string SalepriceAndmrpCalcPercent { get; set; }
        public decimal? MarketDownRate { get; set; }
        public string TouchscreeName { get; set; }
        public string AcceptRemarkbill { get; set; }
        public bool? IsGiftRemarksproducts { get; set; }
        public string AcceptRangeForSerialNumber { get; set; }
        public string OrderType { get; set; }
        public string ManufactureId { get; set; }
    }
}
