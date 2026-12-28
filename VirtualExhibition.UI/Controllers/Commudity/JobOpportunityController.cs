using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Helper.DateTimes;
using VirtualExhibition.UI.Helper.Documents;
using VirtualExhibition.UI.Helper.Entity;
using VirtualExhibition.UI.ViewModel.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Controllers.Commudity
{
    public class JobOpportunityController : BaseController
    {
        private ICompanyService _companyService;
        private IJobOpportunityService _jobOpportunityService;
        private IJobOpportunityRequestService _jobOpportunityRequestService;
        private IEntityHelper _entityHelper;
        private readonly IOptions<AppSettings> _settings;
        private IUnitOfWork _uow;

        ConvertDate convertDate = new ConvertDate();

        public JobOpportunityController(
            ICompanyService companyService,
            IJobOpportunityService jobOpportunityService,
            IJobOpportunityRequestService jobOpportunityRequestService,
            IEntityHelper entityHelper,
            IOptions<AppSettings> settings,
            IUnitOfWork uow)
        {
            _companyService = companyService;
            _jobOpportunityService = jobOpportunityService;
            _jobOpportunityRequestService = jobOpportunityRequestService;
            _entityHelper = entityHelper;
            _settings = settings;
            _uow = uow;
        }

        #region List
        public IActionResult CompanyJobOpportunityList(Guid id)
        {
            var company = _companyService.GetById(id);
            if (company != null)
            {
                var model = new List<JobOpportunityListViewModel>();

                var jobOpportunityList = _jobOpportunityService.GetAll().Where(a => a.UserId == company.UserId).AsEnumerable();
                if (jobOpportunityList.Any())
                {
                    model = Mapper.Map<List<JobOpportunityListViewModel>>(jobOpportunityList);

                    model = model.Select(c => { c.PersianDeadline = convertDate.ConvertMiladiToShamsi((DateTime)c.Deadline, "dd MMMM yyyy"); return c; }).OrderByDescending(a => a.CreatedDate).ToList();
                }

                return View(model);
            }
            else
                return RedirectToAction("Index", "Home");

        }
        #endregion

        #region Request
        public IActionResult JobOpportunityRequest(Guid id)
        {
            var jobOpportunity = _jobOpportunityService.GetById(id);
            if (jobOpportunity != null)
            {
                var model = new JobOpportunityRequestsViewModel();
                model.JobOpportunityId = jobOpportunity.Id;
                setJobOpportunityRequestCode(model);
                string reCaptchClientKey = _settings.Value.GoogleReCaptchaKey.ClientKey;
                model.GoogleRecaptchaResponse = reCaptchClientKey;
                return View(model);
            }
            else
                return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult JobOpportunityRequest(JobOpportunityRequestsViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = Mapper.Map<JobOpportunityRequest>(model);
                obj.Id = Guid.NewGuid();

                if (model.CvImage != null && model.CvImage.Base64Content != null)
                    obj.HasCv = true;

                _entityHelper.UploadDefaultDocument(model.CvImage, obj.Id, model.Code, "JobOpportunityRequest", DocumentType.File);

                obj.CreatedDate = DateTime.Now;
                _jobOpportunityRequestService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = "درخواست شما با موفقیت ثبت شد. پس از بررسی با شماره تلفن وارد شده تماس گرفته میشود. با تشکر..." });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void setJobOpportunityRequestCode(JobOpportunityRequestsViewModel model)
        {
            var existCode = _jobOpportunityRequestService.GetAll().AsEnumerable().Select(b => b.Code);

            if (existCode.Any())
                model.Code = _jobOpportunityRequestService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
            else
                model.Code = 10001;
        }
        #endregion
    }
}