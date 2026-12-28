using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity
{
    public class CompanyViewModel : BaseViewModel
    {
        [Display(Name = "توضیحات کامل شرکت - شامل معرفی شرکت و معرفی محصولات")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Description { get; set; }

        [UIHint("FirstMultiFileUpload")]
        [Display(Name = "فایل های شرکت - شامل فایل های شرکت جهت دانلود کاربران")]
        public MultiFileUploadViewModel Attachments { get; set; }

        [UIHint("SecondMultiFileUpload")]
        [Display(Name = "گالری عکس شرکت - شامل عکس محصولات ، کاتالوگ محصولات به صورت عکس و...")]
        public MultiFileUploadViewModel Gallery { get; set; }

        [UIHint("SingleFileUpload")]
        [Display(Name = "لوگوی شرکت")]
        public FileUploadViewModel DefaultImage { get; set; }

        [UIHint("AudioFileUpload")]
        [Display(Name = "فایل صوتی تبلیغاتی")]
        public FileUploadViewModel AudioFile { get; set; }

        public bool IsEdit { get; set; }
        public int Code { get; set; }
        public Guid UserId { get; set; }
    }
}
