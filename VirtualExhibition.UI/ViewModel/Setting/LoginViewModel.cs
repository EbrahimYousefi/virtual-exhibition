using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.Attributes;

namespace VirtualExhibition.UI.ViewModel.Setting
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "ایمیل / نام کاربری الزامی است")]
        [Display(Name = "ایمیل / نام کاربری")]
        public string Email { get; set; }

        [Required(ErrorMessage = "رمز عبور الزامی است")]
        [Display(Name = "رمز عبور")]
        public string Password { get; set; }
        public string ReturnUri { get; set; }

        [GoogleRecaptchaValidation()]
        [BindProperty(Name = "g-recaptcha-response")]
        public string GoogleRecaptchaResponse { get; set; }
    }
}
