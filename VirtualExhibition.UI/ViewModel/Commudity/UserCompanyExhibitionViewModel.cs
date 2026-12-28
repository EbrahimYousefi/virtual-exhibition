using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class UserCompanyExhibitionViewModel
    {
        public UserCompanyExhibitionViewModel()
        {
            UserCompanies = new List<UserCompanyExhibitionListViewModel>();
            PaginateViewModel = new PaginateViewModel();
        }

        public List<UserCompanyExhibitionListViewModel> UserCompanies { get; set; }
        public PaginateViewModel PaginateViewModel { get; set; }
    }
}
