using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.Attributes;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class JobOpportunityRequestsViewModel : BaseViewModel
    {
        [Display(Name = "نام")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string FirstName { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string LastName { get; set; }

        [Display(Name = "شماره موبایل")]
        [RegularExpression(@"^09[0|1|2|3][0-9]{8}$", ErrorMessage = "شماره موبایل را به درستی وارد کنید")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Mobile { get; set; }

        [Display(Name = "توضیحات تکمیلی")]
        public string Description { get; set; }

        [UIHint("CvFileUpload")]
        [Display(Name = "فایل رزومه (PDF یا DOC) - اختیاری")]
        public FileUploadViewModel CvImage { get; set; }

        public int Code { get; set; }
        public bool HasCv { get; set; }
        public Guid JobOpportunityId { get; set; }

        [GoogleRecaptchaValidation()]
        [BindProperty(Name = "g-recaptcha-response")]
        public string GoogleRecaptchaResponse { get; set; }
    }
}
