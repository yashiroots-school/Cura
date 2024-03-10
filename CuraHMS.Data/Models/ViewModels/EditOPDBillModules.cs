using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EditOPDBillModules
    {
        public List<Tb_OPDBillData> OPDList { get; set; }
        public List<Tb_SonographyData> SonographyList { get; set; }
        public Departments Department { get; set; }
        public List<OPDBillItems> OPDBIllItem { get; set; }
        public PatientRegistration PatientRegistration { get; set; }
        public Tb_AdvanceSummary AdvanceSummary { get; set; }
        public List<Tb_OPDBillData> ddlCEcho { get; set; }
        public Tb_OPDBill OPDBill { get; set; }
        public Tb_SonographyBill SonographyBill { get; set; }

    }
}
