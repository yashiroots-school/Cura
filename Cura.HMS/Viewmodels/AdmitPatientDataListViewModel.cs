using CuraHMS.Data.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Viewmodels
{
    public class AdmitPatientDataListViewModel
    {
        public List<Tb_InPatientDataList> DataList { get; set; }
        public List<Tb_InPatientDataListItem> ListItem { get; set; }
    }
}
