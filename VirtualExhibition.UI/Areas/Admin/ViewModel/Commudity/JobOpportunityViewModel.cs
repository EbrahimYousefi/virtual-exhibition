using Agrin2.Helper.UIHelper.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity
{
    public class JobOpportunityViewModel : BaseViewModel
    {
        [Display(Name = "عنوان فرصت شغلی")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Title { get; set; }

        [Display(Name = "رشته مورد نیاز")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Field { get; set; }

        [Display(Name = "توضیحات کامل")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Description { get; set; }

        [Display(Name = "تعداد مورد نیاز")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public int Number { get; set; }

        [Display(Name = "جنسیت")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public Gender? Gender { get; set; }
        public IEnumerable<SelectListItem> GenderList { get; set; }

        [Display(Name = "مدرک تحصیلی")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public Degree? Degree { get; set; }
        public IEnumerable<SelectListItem> DegreeList { get; set; }

        [Display(Name = "مهلت ارسال")]
        public DateTime? Deadline { get; set; }
        public string PersianDeadline { get; set; }

        public Guid UserId { get; set; }
        public bool IsEdit { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class JobOpportunityViewModelList : BaseViewModel
    {
        [Display(Name = "عنوان فرصت شغلی")]
        public string Title { get; set; }

        [Display(Name = "رشته مورد نیاز")]
        public string Field { get; set; }

        [Display(Name = "تعداد مورد نیاز")]
        public int Number { get; set; }

        [Display(Name = "جنسیت")]
        public Gender Gender { get; set; }

        [Display(Name = "مدرک تحصیلی")]
        public Degree Degree { get; set; }

        [DoNotShow]
        public bool IsDeleted { get; set; }

        [Display(Name = "وضعیت")]
        public string Status
        {
            get
            {
                if (!IsDeleted)
                {
                    return "<span class='badge badge-success'>فعال</span>";
                }
                else
                {
                    return "<span class='badge badge-danger'>غیر فعال</span>";
                }
            }
        }

        [Display(Name = "لیست درخواست ها برای فرصت شغلی")]
        public string UserList { get { return "<a onclick='showJobOpportunityRequestsList(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fas fa-users'></i></a>"; } }

        public string EditCommand { get { return "loadEditJobOpportunityDialog(\"" + Id + "\")"; } }
    }

    public class AdminJobOpportunityViewModelList : BaseViewModel
    {
        [Display(Name = "شرکت")]
        public string UserCompanyName { get; set; }

        [Display(Name = "عنوان فرصت شغلی")]
        public string Title { get; set; }

        [Display(Name = "رشته مورد نیاز")]
        public string Field { get; set; }

        [Display(Name = "تعداد مورد نیاز")]
        public int Number { get; set; }

        [Display(Name = "جنسیت")]
        public Gender Gender { get; set; }

        [Display(Name = "مدرک تحصیلی")]
        public Degree Degree { get; set; }

        [DoNotShow]
        public bool IsDeleted { get; set; }

        [Display(Name = "وضعیت")]
        public string Status
        {
            get
            {
                if (!IsDeleted)
                {
                    return "<span class='badge badge-success'>فعال</span>";
                }
                else
                {
                    return "<span class='badge badge-danger'>غیر فعال</span>";
                }
            }
        }

        [Display(Name = "لیست درخواست ها برای فرصت شغلی")]
        public string UserList { get { return "<a onclick='showJobOpportunityRequestsList(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fas fa-users'></i></a>"; } }
    }

    public class JobOpportunityRequestsViewModelList : BaseViewModel
    {
        [Display(Name = "نام")]
        public string FirstName { get; set; }

        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; }

        [Display(Name = "شماره موبایل")]
        public string Mobile { get; set; }

        [DoNotShow]
        public string Description { get; set; }

        [Display(Name = "توضیحات تکمیلی")]
        public string ShowDescription
        {
            get
            {
                if (string.IsNullOrEmpty(Description))
                {
                    return "هیچ توضیحاتی ثبت نشده است";
                }
                else
                {
                    return "<button onclick='showDescription(\"" + Id + "\")' style='color: white' type='button' class='btn btn-bg-success font-weight-bold'>مشاهده توضیحات</button>";
                }
            }
        }

        [DoNotShow]
        public bool HasCv { get; set; }

        [Display(Name = "رزومه")]
        public string Status
        {
            get
            {
                if (!HasCv)
                {
                    return "فایل رزومه ارسال نشده است";
                }
                else
                {
                    return "<button onclick='downloadCv(\"" + Id + "\")' style='color: white' type='button' class='btn btn-bg-primary font-weight-bold'>دانلود رزومه</button>";
                }
            }
        }
    }
}
