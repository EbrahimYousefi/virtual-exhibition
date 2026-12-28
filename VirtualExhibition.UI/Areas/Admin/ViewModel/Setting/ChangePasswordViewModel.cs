using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Setting
{
    public class ChangePasswordViewModel
    {
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "رمز عبور قبلی")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "رمز عبور جدید")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,}$", ErrorMessage = "رمز باید حداقل 8 حرف داشته باشد و حداقل شامل یک حرف، یک عدد و یک کاراکتر خاص باشد (به عنوان مثال @ $!٪ * #؟ &)")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "تایید رمز")]
        [Compare("NewPassword", ErrorMessage = "پسورد مطابقت ندارد")]
        public string ConfirmNewPassword { get; set; }
    }
}
