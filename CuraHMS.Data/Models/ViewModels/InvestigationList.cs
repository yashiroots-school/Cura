using System.Collections.Generic;

namespace CuraHMS.Data.Models.ViewModels
{
    public class InvestigationLists
    {
        public int InvestigationListId { get; set; }
        public string InvestigationListName { get; set; }
        public string InvestigationCategoryName { get; set; }
        public List<InvestigationSubLists> InvestigationSubLists { get; set; }
    }
    public class InvestigationSubLists
    {
        public int InvestigationSubListId { get; set; }
        public string InvestigationSubListName { get; set; }
        public string NormalValue { get; set; }
        public string Result { get; set; }
        public string Unit { get; set; }
        public string CategoryName { get; set; }
        public int InvestigationListId { get; set; }
        public string NegativeValue { get; set; }
    }
}