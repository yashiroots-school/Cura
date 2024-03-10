using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class ConsultancySummary
    {
        public string Name { get; set; }
        public long BillNo { get; set; }
        public string EchoBillNo { get; set; }
        public DateTime Date { get; set; }
        public double TotalAmount { get; set; }
        public double Discount { get; set; }
        public double TotalRecieved { get; set; }
        public double DueAmount { get; set; }
        public double PreDue { get; set; }
        public double ReturnAmount { get; set; }
        public double GrandTotal { get; set; }
        public string StaffName { get; set; }
        public int? ReturnUserId { get; set; }
        public string Doctor { get; set; }
        public string Department { get; set; }
        public string ReturnStaffName { get; set; }

    }

    public class PrintConsutancySummary
    {
        public double TotalAmount { get; set; }
        public double Discount { get; set; }
        public double TotalRecieved { get; set; }
        public double DueAmount { get; set; }
        public double PreDue { get; set; }
        public double ReturnAmount { get; set; }

        public List<ConsultancySummary> ConsultancySummary { get; set; }
    }

    public class ConsultancyBillDTO
    {
        public long ConsultancyBillId { get; set; }

        public DateTime BillDate { get; set; }
        public long PatientRegistrationId { get; set; }

        public long UserId { get; set; }
        public int? ReturnUserId { get; set; }
        public DateTime? ReturnDatetime { get; set; }
        public long? HospitalVisitId { get; set; }
       
        public int? ConsultancyBillDataId { get; set; }

        public double TotalAmount { get; set; }
        public double ReceivedAmount { get; set; }
        public double ReturnAmount { get; set; }

        public long? EditedUserId { get; set; }
        public string CreatedBy { get; set; }
        public string EditedBy { get; set; }
        public string PatientName { get; set; }
        public CuraHMS.Data.Models.Tables.Tb_PatientRegistration Tb_PatientRegistration { get; set; }
    }
}
