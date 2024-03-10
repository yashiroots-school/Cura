using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class BillSearchModel
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CardNo{ get; set; }
        public string BillNumber { get; set; }
        public string BillDate { get; set; }
        public string ReturnDatetime { get; set; }
        public double TotalAmount { get; set; }
        public double ReturnAmount { get; set; }
        public string TestNames { get; set; }
        public string LabBillId { get; set; }
        public string ReportStatus { get; set; }
    }
}
