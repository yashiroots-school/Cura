using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class EditDentalBillModules
    {
        public List<Tb_DentalBillData> DentalList { get; set; }
        public List<Tb_SonographyData> SonographyList { get; set; }
        public Departments Department { get; set; }
        public List<DentalBillItems> DentalBIllItem { get; set; }
        public PatientRegistration PatientRegistration { get; set; }
        public Tb_AdvanceSummary AdvanceSummary { get; set; }
        public List<Tb_DentalBillData> ddlCEcho { get; set; }
        public Tb_DentalBill DentalBill { get; set; }
        public Tb_SonographyBill SonographyBill { get; set; }

    }
}
