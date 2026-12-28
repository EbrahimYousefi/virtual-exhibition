using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity;
using VirtualExhibition.UI.Attributes;
using VirtualExhibition.UI.Controllers;
using VirtualExhibition.UI.Helper.DateTimes;
using VirtualExhibition.UI.Helper.Documents;
using VirtualExhibition.UI.Helper.Entity;
using static VirtualExhibition.UI.Attributes.AuthorizationAttribute;

namespace VirtualExhibition.UI.Areas.Users.Controllers.Commudity
{
    [Authorization(Type = AuthorizationType.User)]
    [Area("Users")]
    public class JobOpportunityController : BaseController
    {
        private IUserService _userService;
        private IJobOpportunityService _jobOpportunityService;
        private IJobOpportunityRequestService _jobOpportunityRequestService;
        private IDocumentService _documentService;
        private IEntityHelper _entityHelper;
        private IUnitOfWork _uow;

        ConvertDate convertDate = new ConvertDate();

        public JobOpportunityController(
            IUserService userService,
            IJobOpportunityService jobOpportunityService,
            IJobOpportunityRequestService jobOpportunityRequestService,
            IDocumentService documentService,
            IEntityHelper entityHelper,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _jobOpportunityService = jobOpportunityService;
            _jobOpportunityRequestService = jobOpportunityRequestService;
            _documentService = documentService;
            _entityHelper = entityHelper;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var jobOpportunityList = _jobOpportunityService.GetAll().Where(a => a.UserId == CurrentUser.UserId);

            if (!string.IsNullOrEmpty(filterParameters))
            {
                jobOpportunityList = jobOpportunityFilter(filterParameters, jobOpportunityList);
            }

            var pagesCount = await getPagesCount(jobOpportunityList);
            jobOpportunityList = jobOpportunityList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<JobOpportunityViewModelList>>(jobOpportunityList);

            var awroGridNuilder = new Agrin2GridBuilder<JobOpportunityViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<JobOpportunity> jobOpportunityFilter(string filterParameters, IQueryable<JobOpportunity> jobOpportunityList)
        {
            jobOpportunityList = jobOpportunityList.Where(c => c.Title.ToLower().Contains(filterParameters.ToLower())
                                        || c.Description.ToLower().Contains(filterParameters.ToLower())
                                        || c.Field.ToLower().Contains(filterParameters.ToLower()));
            return jobOpportunityList;
        }

        private async Task<int> getPagesCount(IQueryable<JobOpportunity> jobOpportunityList)
        {
            var jobOpportunityCount = await jobOpportunityList.CountAsync();
            var pagesCount = jobOpportunityCount / ElementsCountPerPage + (jobOpportunityCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new JobOpportunityViewModel();
            model.UserId = CurrentUser.UserId;
            loadGenderType(model);
            loadDegreeType(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(JobOpportunityViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(model.PersianDeadline))
                {
                    model.Deadline = convertDate.ConvertShamsiToMiladi(model.PersianDeadline);

                    if (model.Deadline <= DateTime.UtcNow)
                        return Json(new { success = false, message = "مهلت ارسال باید بعد از تاریخ فعلی تنظیم شود" });
                }

                var obj = Mapper.Map<JobOpportunity>(model);
                obj.CreatedDate = DateTime.Now;
                _jobOpportunityService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = "فرصت شغلی نظر با موفقیت اضافه شد" });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _jobOpportunityService.GetById(id);
            var model = Mapper.Map<JobOpportunityViewModel>(obj);

            if (model.Deadline != null)
                model.PersianDeadline = convertDate.ConvertMiladiToShamsi((DateTime)model.Deadline, "yyyy/MM/dd");

            model.IsEdit = true;
            loadGenderType(model);
            loadDegreeType(model);
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(JobOpportunityViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(model.PersianDeadline))
                {
                    model.Deadline = convertDate.ConvertShamsiToMiladi(model.PersianDeadline);

                    if (model.Deadline <= DateTime.UtcNow)
                        return Json(new { success = false, message = "مهلت ارسال باید بعد از تاریخ فعلی تنظیم شود" });
                }

                var obj = _jobOpportunityService.GetById(model.Id);
                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = "فرصت شغلی مورد نظر با موفقیت ویرایش شد" });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _jobOpportunityService.GetById(id);
            if (obj != null)
            {
                deleteAllJobOpportunityRequest(obj);
                _jobOpportunityService.Delete(obj);
                _uow.Save();
                return Json(new { success = true, message = "فرصت شغلی با موفقیت انجام شد" });
            }
            else
                return Json(new { success = false, message = "فرصت شغلی مورد نظر قابل حذف نمی باشد" });
        }

        private void deleteAllJobOpportunityRequest(JobOpportunity obj)
        {
            var jobOpportunityServiceReqList = _jobOpportunityRequestService.GetAll().Where(a => a.JobOpportunityId == obj.Id);
            if (jobOpportunityServiceReqList.Any())
            {
                foreach (var item in jobOpportunityServiceReqList)
                {
                    _entityHelper.DeleteAllDocuments(item.Id, item.Code, "JobOpportunityRequest");
                    _jobOpportunityRequestService.Delete(item);
                }
            }
        }
        #endregion

        #region Requests List
        public IActionResult ShowJobOpportunityRequestsList(Guid id)
        {
            return View(model: id);
        }

        public IActionResult Requests(Guid id)
        {
            return View(model: id);
        }

        public async Task<IActionResult> RequestsList(Guid id, int pageNumber = 1, string filterParameters = null)
        {
            var jobOpportunityRequestsList = _jobOpportunityRequestService.GetAll().Where(a => a.JobOpportunityId == id);

            if (!string.IsNullOrEmpty(filterParameters))
            {
                jobOpportunityRequestsList = jobOpportunityRequestsFilter(filterParameters, jobOpportunityRequestsList);
            }

            var pagesCount = await getRequestsPagesCount(jobOpportunityRequestsList);
            jobOpportunityRequestsList = jobOpportunityRequestsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<JobOpportunityRequestsViewModelList>>(jobOpportunityRequestsList);

            var awroGridNuilder = new Agrin2GridBuilder<JobOpportunityRequestsViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<JobOpportunityRequest> jobOpportunityRequestsFilter(string filterParameters, IQueryable<JobOpportunityRequest> jobOpportunityRequestsList)
        {
            jobOpportunityRequestsList = jobOpportunityRequestsList.Where(c => c.FirstName.ToLower().Contains(filterParameters.ToLower())
                                        || c.LastName.ToLower().Contains(filterParameters.ToLower())
                                        || c.Mobile.ToLower().Contains(filterParameters.ToLower()));
            return jobOpportunityRequestsList;
        }

        private async Task<int> getRequestsPagesCount(IQueryable<JobOpportunityRequest> jobOpportunityRequestsList)
        {
            var jobOpportunityRequestsCount = await jobOpportunityRequestsList.CountAsync();
            var pagesCount = jobOpportunityRequestsCount / ElementsCountPerPage + (jobOpportunityRequestsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        public IActionResult ShowJobOpportunityDescription(Guid id)
        {
            var jobOpportunityRequests = _jobOpportunityRequestService.GetById(id);
            return View(model: jobOpportunityRequests.Description);
        }

        public IActionResult DownloadCv(Guid id)
        {
            var jobOpportunityRequests = _jobOpportunityRequestService.GetById(id);
            if (jobOpportunityRequests != null)
            {
                var cv = _documentService.GetAll().Where(a => a.RelatedId == id && a.DocumentType == DocumentType.File).FirstOrDefault();
                if (cv != null)
                {
                    return Json(new { success = true, message = "فایل رزومه با موفقیت دانلود شد", fileName = cv.FileName, code = jobOpportunityRequests.Code });
                }
            }

            return Json(new { success = false, message = "خطایی رویی داده است!!!" });
        }
        #endregion

        #region Other Function
        private static void loadGenderType(JobOpportunityViewModel model)
        {
            model.GenderList = ListHelper.GetEnumItems<Gender>(withSelecteItems: true);
        }

        private static void loadDegreeType(JobOpportunityViewModel model)
        {
            model.DegreeList = ListHelper.GetEnumItems<Degree>(withSelecteItems: true);
        }
        #endregion
    }
}
