using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EditXrayBillModules
    {
        public List<Tb_XrayBillData> XrayList { get; set; }
        public List<Tb_SonographyData> SonographyList { get; set; }
        public Departments Department { get; set; }
        public List<XrayBillItems> XrayBIllItem { get; set; }
        public PatientRegistration PatientRegistration { get; set; }
        public Tb_AdvanceSummary AdvanceSummary { get; set; }
        public List<Tb_XrayBillData> ddlCEcho { get; set; }
        public Tb_XrayBill XrayBill { get; set; }
        public Tb_SonographyBill SonographyBill { get; set; }
    }
}
