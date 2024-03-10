using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EditMortuaryBillModules
    {
        public List<Tb_MortuaryBillData> MortuaryList { get; set; }
        public List<Tb_SonographyData> SonographyList { get; set; }
        public Departments Department { get; set; }
        public List<MortuaryBillItems> MortuaryBIllItem { get; set; }
        public PatientRegistration PatientRegistration { get; set; }
        public Tb_AdvanceSummary AdvanceSummary { get; set; }
        public List<Tb_MortuaryBillData> ddlCEcho { get; set; }
        public Tb_MortuaryBill MortuaryBill { get; set; }
        public Tb_SonographyBill SonographyBill { get; set; }

    }
}
