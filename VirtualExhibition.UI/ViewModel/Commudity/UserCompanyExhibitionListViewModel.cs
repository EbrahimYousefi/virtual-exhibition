using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class UserCompanyExhibitionListViewModel
    {
        public Guid UserId { get; set; }
        public string CompanyTitle { get; set; }
        public int CompanyCode { get; set; }
        public string ExhibitionTitle { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
