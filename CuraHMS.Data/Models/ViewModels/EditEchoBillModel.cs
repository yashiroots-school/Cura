using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EditEchoBillModel
    {
        public List<Tb_EchoBillData> EchoList { get; set; }
        public Departments Department { get; set; }
        public List<EchoBIllItemModel> EchoBIllItem { get; set; }
        public PatientRegistration PatientRegistration { get; set; }
        public Tb_AdvanceSummary AdvanceSummary { get; set; }
        public List<Tb_EchoBillData> ddlCEcho{ get; set; }
        public Tb_EchoBill EchoBill { get; set; }
    }
}
