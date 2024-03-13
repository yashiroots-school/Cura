using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CuraHMS.Data.Models.Tables;

namespace Cura.HMS.Viewmodels
{
    public class DayChargeConfigViewModel
    {
        public string ChargeName { get; set; }
        public decimal RatePercentage { get; set; }
        public string FromTime { get; set; }
        public List<string> FromTimeList { get; set; }
        public string ToTime { get; set; }
        public List<string> ToTimeList { get; set; }
        public string Hours { get; set; }
        public List<Tb_DayChargeConfiguration> Data { get; set; }
        public List<string> RoomType { get; set; }
        public string successMsg { get; set; }
        public string errorMsg { get; set; }

        public DayChargeConfigViewModel()
        {
            this.Data = new List<Tb_DayChargeConfiguration>();
            this.FromTimeList = new List<string>();
            this.ToTimeList = new List<string>();
            this.RoomType = new List<string>();
            for (int i = 0; i < 24; i++)
            {
                FromTimeList.Add(string.Format("{0}:{1}", i.ToString("00"), "00"));
                //FromTimeList.Add(string.Format("{0}:{1}", i.ToString("00"), "30"));
                ToTimeList.Add(string.Format("{0}:{1}", i.ToString("00"), "00"));
                //ToTimeList.Add(string.Format("{0}:{1}", i.ToString("00"), "30"));
            }
        }
    }
}
