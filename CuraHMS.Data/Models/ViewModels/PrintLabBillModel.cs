using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class PrintLabBillModel
    {
        public List<InvestigationLists> InvestigationList { get; set; }
        public string Date { get; set; }
        public string BillNumber { get; set; }
        public string Name { get; set; }
        public string Age { get; set; }
        public string Sex { get; set; }
        public string Doctor { get; set; }
        public string DoctorId { get; set; }
        public string Department { get; set; }
        public string DepartmentId { get; set; }
        public string CardNo { get; set; }
    }
}
