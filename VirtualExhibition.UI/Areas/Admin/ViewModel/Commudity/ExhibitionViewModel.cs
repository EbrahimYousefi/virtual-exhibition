using Agrin2.Helper.UIHelper.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity
{
    public class ExhibitionViewModel : BaseViewModel
    {
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Title { get; set; }

        [Display(Name = "موضوع")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Subject { get; set; }

        [Display(Name = "توضیحات")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Description { get; set; }

        [Display(Name = "تاریخ شروع")]
        public DateTime StartDate { get; set; }

        [Display(Name = "تاریخ پایان")]
        public DateTime EndDate { get; set; }

        [Display(Name = "نوع رویداد")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public ExhibitionType? ExhibitionType { get; set; }

        public IEnumerable<SelectListItem> ExhibitionTypeList { get; set; }

        [Display(Name = "قیمت")]
        public float Price { get; set; }

        [UIHint("SingleFileUpload")]
        [Display(Name = "پوستر رویداد")]
        public FileUploadViewModel DefaultImage { get; set; }

        public int Code { get; set; }
        public bool IsEdit { get; set; }
        public bool IsDeleted { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string PersianStartDate { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string PersianEndDate { get; set; }
    }

    public class ExhibitionViewModelList : BaseViewModel
    {
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        [Display(Name = "موضوع")]
        public string Subject { get; set; }

        [DoNotShow]
        public DateTime StartDate { get; set; }

        [DoNotShow]
        public DateTime EndDate { get; set; }

        [DoNotShow]
        public bool IsDeleted { get; set; }

        [Display(Name = "تاریخ شروع")]
        public string PersianStartDate { get; set; }

        [Display(Name = "تاریخ پایان")]
        public string PersianEndDate { get; set; }

        [Display(Name = "وضعیت برگزاری")]
        public string Status
        {
            get
            {
                if (StartDate <= DateTime.Now && EndDate > DateTime.Now)
                {
                    return "<span class='badge badge-success'>فعال</span>";
                }
                else if (EndDate <= DateTime.Now)
                {
                    return "<span class='badge badge-danger'>اتمام یافته</span>";
                }
                else
                {
                    return "<span class='badge badge-info'>شروع نشده</span>";
                }
            }
        }

        [Display(Name = "لیست شرکت های رویداد")]
        public string UserList { get { return "<a onclick='showExhibitionUserList(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fas fa-users'></i></a>"; } }

        public string EditCommand { get { return "loadEditExhibitionDialog(\"" + Id + "\")"; } }
    }
}