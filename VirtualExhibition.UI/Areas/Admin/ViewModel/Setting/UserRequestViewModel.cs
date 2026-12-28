using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Setting
{
    public class UserRequestViewModel : BaseViewModel
    {
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }

        [Display(Name = "نام شرکت")]
        public string CompanyName { get; set; }

        [Display(Name = "شماره ثبت")]
        public string RegistrationNumber { get; set; }

        [Display(Name = "کدملی مدیر عامل")]
        public string CEONationalCode { get; set; }

        [Display(Name = "شماره بهره برداری")]
        public string OperationNumber { get; set; }

        [Display(Name = "موبایل")]
        public string Mobile { get; set; }

        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        [Display(Name = "رویداد")]
        public string ExhibitionTitle { get; set; }
    }

    public class UserRequestViewModelList : BaseViewModel
    {
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }

        [Display(Name = "نام شرکت")]
        public string CompanyName { get; set; }

        [Display(Name = "شماره ثبت")]
        public string RegistrationNumber { get; set; }

        [Display(Name = "رویداد")]
        public string ExhibitionTitle { get; set; }

        public string EditCommand { get { return "loadEditUserRequestDialog(\"" + Id + "\")"; } }
    }
}
