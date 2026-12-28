using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Email
{
    public class AcceptUserRequestEmailViewModel
    {
        public string UserName { get; set; }
        public string ExhibitionTitle { get; set; }
        public string PageLink { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string CompanyName { get; set; }
    }
}
