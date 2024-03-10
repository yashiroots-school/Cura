using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_SupplyInformation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long SupplyInformationId { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string DealerTypeGS { get; set; }
        public string GSTNumber { get; set; }
        public string AadharNumber { get; set; }
        public string Abbreviation { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Pincode { get; set; }
        public string SupplierCategoryCode { get; set; }
        public string Transport { get; set; }
        public string Telephone { get; set; }
        public string ReturnMode { get; set; }
        public string LessPercentage { get; set; }
        public string SupplierTolerance { get; set; }
        public string ReturnAdjustment { get; set; }
        public string ExpiryDamageRateMode { get; set; }
        public string PurchaseLocationofExiseDuty { get; set; }
        public decimal? MrpToleranceAmt { get; set; }
        public decimal? MarginwithCST { get; set; }
        public decimal? MrpNegativeToleranceAmt { get; set; }
        public string CSTComputation { get; set; }
        public string ProductDiscAffectsMargin { get; set; }
        public string ContactPerson { get; set; }
        public string Prefix { get; set; }

        //public virtual Tb_PurchaseOrderDetails Tb_PurchaseOrderDetails { get; set; }

    }
}
