using Agrin2.Helper.UIHelper.Gird;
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
using static VirtualExhibition.UI.Attributes.AuthorizationAttribute;

namespace VirtualExhibition.UI.Areas.Admin.Controllers.Commudity
{
    [Authorization(Type = AuthorizationType.Admin)]
    [Area("Admin")]
    public class JobOpportunityController : BaseController
    {
        private IUserService _userService;
        private IJobOpportunityService _jobOpportunityService;
        private IJobOpportunityRequestService _jobOpportunityRequestService;
        private IDocumentService _documentService;

        public JobOpportunityController(
            IUserService userService,
            IJobOpportunityService jobOpportunityService,
            IJobOpportunityRequestService jobOpportunityRequestService,
            IDocumentService documentService,
            IHttpContextAccessor httpContextAccessor) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _jobOpportunityService = jobOpportunityService;
            _jobOpportunityRequestService = jobOpportunityRequestService;
            _documentService = documentService;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var jobOpportunityList = _jobOpportunityService.GetAll().Include(a => a.User).AsQueryable();

            if (!string.IsNullOrEmpty(filterParameters))
            {
                jobOpportunityList = jobOpportunityFilter(filterParameters, jobOpportunityList);
            }

            var pagesCount = await getPagesCount(jobOpportunityList);
            jobOpportunityList = jobOpportunityList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<AdminJobOpportunityViewModelList>>(jobOpportunityList);

            var awroGridNuilder = new Agrin2GridBuilder<AdminJobOpportunityViewModelList>(result, ElementsCountPerPage, pageNumber);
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
    }
}