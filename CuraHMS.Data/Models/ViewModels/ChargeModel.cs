using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.ViewModels
{
    public class ChargeModel
    {
        public List<TestChargesModel> TestCharges { get; set; }
    }
    public class TestChargesModel
    {
        public int InvestigationListId { get; set; }
        public string TestName { get; set; }
        public decimal Charges { get; set; }
    }
}
