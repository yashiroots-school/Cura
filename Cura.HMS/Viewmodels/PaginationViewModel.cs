using CuraHMS.Data.Models.ViewModels;
using System.Collections.Generic;

namespace Cura.HMS.Viewmodels
{
    public class PurchaseOrderReportViewModel
    {
        public List<PurchaseOrderReportModel> Data { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
        public int PageSize { get; set; }
    }
}
