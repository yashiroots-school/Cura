using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class SonographyBill
    {
         public int SonographyBillId { get; set; }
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
        public List<SonographyBillItems>SonographyBillItems { get; set; }
        public double AdvanceSummary { get; set; }
        public bool InPatient { get; set; }
        public int DepartmentId { get; set; }
        public string UserName { get; set; }
        public string ReturnBy { get; set; }
    }
    public class SonographyBillItems
    {
        public int SonographyBillItemId { get; set; }
        public int SonographyBillId { get; set; }
        public int SonographyDataId { get; set; }
        public int Amount { get; set; }
    }
}

