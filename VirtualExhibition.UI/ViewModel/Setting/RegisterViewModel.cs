using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.Attributes;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Setting
{
    public class RegisterViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نام کاربری")]
        [Remote("CheckUserName", "Account", HttpMethod = "Post", ErrorMessage = "نام کاربری وارد شده تکراری است")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "رمز عبور")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,}$", ErrorMessage = "رمز باید حداقل 8 حرف داشته باشد و حداقل شامل یک حرف، یک عدد و یک کاراکتر خاص باشد (به عنوان مثال @ $!٪ * #؟ &)")]
        public string Password { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "تایید رمز")]
        [Compare("Password", ErrorMessage = "پسورد مطابقت ندارد")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نام کامل شرکت")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "شماره ثبت شرکت")]
        public string RegistrationNumber { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "شماره بهره برداری شرکت")]
        public string OperationNumber { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "کد ملی مدیر عامل")]
        public string CEONationalCode { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "شماره تلفن")]
        [Remote("CheckMobile", "Account", HttpMethod = "Post", ErrorMessage = "شماره تلفن وارد شده تکراری است")]
        [RegularExpression(@"^09[0|1|2|3][0-9]{8}$", ErrorMessage = "شماره تلفن را به درستی وارد کنید")]
        public string Mobile { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "ایمیل")]
        [Remote("CheckEmail", "Account", HttpMethod = "Post", ErrorMessage = "ایمیل وارد شده تکراری است")]
        [EmailAddress(ErrorMessage = "لطفا ایمیل را به درستی وارد کنید")]
        public string Email { get; set; }

        [GoogleRecaptchaValidation()]
        [BindProperty(Name = "g-recaptcha-response")]
        public string GoogleRecaptchaResponse { get; set; }

        public int Code { get; set; }
        public int ExhibitionCode { get; set; }
        public string ExhibitionTitle { get; set; }
        public Guid ExhibitionId { get; set; }
    }
}
