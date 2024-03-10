using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EditPhysiotherapyBillModules
    {
        public List<Tb_PhysiotherapyBillData> PhysiotherapyList { get; set; }
        public List<Tb_SonographyData> SonographyList { get; set; }
        public Departments Department { get; set; }
        public List<PhysiotherapyBillItems> PhysiotherapyBIllItem { get; set; }
        public PatientRegistration PatientRegistration { get; set; }
        public Tb_AdvanceSummary AdvanceSummary { get; set; }
        public List<Tb_PhysiotherapyBillData> ddlCEcho { get; set; }
        public Tb_PhysiotherapyBill PhysiotherapyBill { get; set; }
        public Tb_SonographyBill SonographyBill { get; set; }

    }
}
