using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EditBloodBankBillModules
    {
        public List<Tb_BloodBankBillData> BloodBankList { get; set; }
        public List<Tb_SonographyData> SonographyList { get; set; }
        public Departments Department { get; set; }
        public List<BloodBankBillItems> BloodBankBIllItem { get; set; }
        public PatientRegistration PatientRegistration { get; set; }
        public Tb_AdvanceSummary AdvanceSummary { get; set; }
        public List<Tb_BloodBankBillData> ddlCEcho { get; set; }
        public Tb_BloodBankBill BloodBankBill { get; set; }
        public Tb_SonographyBill SonographyBill { get; set; }

    }
}
