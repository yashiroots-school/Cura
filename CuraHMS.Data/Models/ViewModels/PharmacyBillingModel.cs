using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
   public class PharmacyBillingModel : PharmacySaleModel
    {
        public List<PharmacyBillingStockModel> StockModels { get; set; }
        public string DischargedOn { get; set; }
        public bool IsAdvancePayment { get; set; }
        public string PatientType { get; set; }
        public string PatientCategory { get; set; }
        public int PharmacySaleItemId { get; set; }
        public string DoctorName { get; set; }
        public DateTime PatientRegDate { get; set; }
        public decimal? Adjustamount { get; set; }
        public string CreateDate { get; set; }
        public Int64 MedicineId { get; set; }
        public bool InPaitent { get; set; }
    }
    public class Departments 
    {
        public long DeptId { get; set; }
        public string DeptName { get; set; }
        public string DoctorName { get; set; }
        public long DoctorId { get; set; }
    }

    public class PharmacySaleDetails
    {
        public long PharmacySaleId { get; set; }
        public long PatientRegistrationId { get; set; }
    }
    public class PharmacySaleReportModel
    {
        public List<PharmacyBillingModel> PharmacyBillingModel { get; set; }
        public List<Departments> Department { get; set; }
        public List<ProductInformationModel> Products { get; set; }
        public List<Tb_DataListItem> DataListItem { get; set; }
        public List<AspNetUser> DataUserList { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string ReportType { get; set; }

    }
    public class AspNetUser
    {
        public int Id { get; set; }
        public string UserName { get; set; }
    }
   // [Table("AspNetUsers")]
    //public class AspNetUsers
    //{[Key]
    //    public int Id { get; set; }
    //    public string UserName { get; set; }
    //}
}
