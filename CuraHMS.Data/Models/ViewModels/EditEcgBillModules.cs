using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EditEcgBillModules
    {
        public List<Tb_EcgBillData> EcgList { get; set; }
        public List<Tb_SonographyData> SonographyList { get; set; }
        public Departments Department { get; set; }
        public List<EcgBillItems> EcgBIllItem { get; set; }
        public PatientRegistration PatientRegistration { get; set; }
        public Tb_AdvanceSummary AdvanceSummary { get; set; }
        public List<Tb_EcgBillData> ddlCEcho { get; set; }
        public Tb_EcgBill EcgBill { get; set; }
        public Tb_SonographyBill SonographyBill { get; set; }
   
    }
}
