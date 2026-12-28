using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Setting
{
    public class UserViewModel : BaseViewModel
    {
        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string UserName { get; set; }

        [Display(Name = "رمز عبور")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,}$", ErrorMessage = "رمز باید حداقل 8 حرف داشته باشد و حداقل شامل یک حرف، یک عدد و یک کاراکتر خاص باشد (به عنوان مثال @ $!٪ * #؟ &)")]
        public string Password { get; set; }

        [Display(Name = "تایید رمز عبور")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Compare("Password", ErrorMessage = "پسورد مطابقت ندارد")]
        public string ConfirmPassword { get; set; }

        [Display(Name = "نام شرکت")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string CompanyName { get; set; }

        [Display(Name = "شماره ثبت")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string RegistrationNumber { get; set; }

        [Display(Name = "نام هیئت مدیره")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string BoardName { get; set; }

        [Display(Name = "نام مدیر عامل")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string CEOName { get; set; }

        [Display(Name = "کدملی مدیر عامل")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string CEONationalCode { get; set; }

        [Display(Name = "شماره بهره برداری")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string OperationNumber { get; set; }

        [Display(Name = "موبایل")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [RegularExpression(@"^09[0|1|2|3][0-9]{8}$", ErrorMessage = "شماره تلفن را به درستی وارد کنید")]
        public string Mobile { get; set; }

        [Display(Name = "ایمیل")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [EmailAddress(ErrorMessage = "لطفا ایمیل را به درستی وارد کنید")]
        public string Email { get; set; }

        [Display(Name = "آدرس")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Address { get; set; }

        [Display(Name = "نوع کاربر")]
        [Required]
        public UserType? UserType { get; set; }
        public IEnumerable<SelectListItem> UserTypeList { get; set; }

        public int Code { get; set; }
        public bool IsEdit { get; set; }
        public string CurrentEmail { get; set; }
        public string CurrentMobile { get; set; }
        public string CurrentUserName { get; set; }
        public bool IsConfirmed { get; set; }
        public bool IsApproved { get; set; }
    }

    public class UserViewModelList : BaseViewModel
    {
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }

        [Display(Name = "نام شرکت")]
        public string CompanyName { get; set; }

        [Display(Name = "موبایل")]
        public string Mobile { get; set; }

        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        [Display(Name = "نوع کاربر")]
        public UserType UserType { get; set; }
        public string EditCommand { get { return "loadEditUserDialog(\"" + Id + "\")"; } }
    }
}
