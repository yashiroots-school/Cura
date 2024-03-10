using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EditAmbulanceBillModel
    {
        public List<Tb_AmbulanceData> AmbulanceList { get; set; }
        public Departments Department { get; set; }
        public List<AmbulanceBillItemModel> AmbulaceBIllItem { get; set; }
        public PatientRegistration PatientRegistration { get; set; }
        public Tb_AdvanceSummary AdvanceSummary { get; set; }
        public List<Tb_AmbulanceData> ddlCEcho { get; set; }
        public Tb_AmbulanceBill AmbulanceBill { get; set; }
    }
}
