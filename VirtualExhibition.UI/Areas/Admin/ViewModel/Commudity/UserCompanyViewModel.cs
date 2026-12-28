using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity
{
    public class UserCompanyViewModel
    {
        public bool HasCompany { get; set; }
        public Guid CompanyId { get; set; }
        public Guid ExhibitionId { get; set; }
    }
}
