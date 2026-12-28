using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Setting
{
    public class UserInformationViewModel : BaseViewModel
    {
        public string UserName { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string ExhibitionTitle { get; set; }
        public int ExhibitionCode { get; set; }
        public Guid ExhibitionId { get; set; }
        public Guid? CompanyId { get; set; }
        public int CompanyCode { get; set; }
        public UserType? UserType { get; set; }
        public int Code { get; set; }
        public bool HasCompany { get; set; }
        public bool HasPlan { get; set; }

        public DocumentViewModel ProfilePhoto { get; set; }
    }
}
