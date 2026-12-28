using Agrin2.Helper.UIHelper.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Blog
{
    public class NewsViewModel : BaseViewModel
    {
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Title { get; set; }

        [Display(Name = "متن خبر")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Description { get; set; }

        [UIHint("MultiFileUpload")]
        [Display(Name = "گالری تصاویر")]
        public MultiFileUploadViewModel Attachments { get; set; }

        [UIHint("SingleFileUpload")]
        [Display(Name = "تصویر اصلی")]
        public FileUploadViewModel DefaultImage { get; set; }

        [Display(Name = "خبر مربوط به کدام رویداد است؟")]
        public Guid? ExhibitionId { get; set; }
        public IEnumerable<SelectListItem> ExhibitionList { get; set; }

        public bool IsEdit { get; set; }
        public int Code { get; set; }
        public Guid CreatorId { get; set; }
    }

    public class NewsViewModelList : BaseViewModel
    {
        [Display(Name = "تاریخ خبر")]
        public string PersianCreatedDate { get; set; }

        [DoNotShow]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "کد خیر")]
        public int Code { get; set; }

        [Display(Name = "عنوان")]
        public string Title { get; set; }

        [Display(Name = "رویداد")]
        public string ExhibitionTitle { get; set; }

        public string EditCommand { get { return "loadEditNewsDialog(\"" + Id + "\")"; } }
    }
}
