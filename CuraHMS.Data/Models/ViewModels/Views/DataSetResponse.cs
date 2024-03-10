using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels.Views
{    
    public class DataSetResponse
    {
        public List<dynamic> Data { get; set; }
        public int TotalRecord { get; set; }
    }
}
