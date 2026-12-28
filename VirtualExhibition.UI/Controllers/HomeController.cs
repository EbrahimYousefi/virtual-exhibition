using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Helper.Email;
using VirtualExhibition.UI.ViewModel.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private IExhibitionService _exhibitionService;
        private IUserService _userService;
        private IEmailSender _emailSender;

        public HomeController(
            ILogger<HomeController> logger,
            IExhibitionService exhibitionService,
            IUserService userService,
            IEmailSender emailSender)
        {
            _logger = logger;
            _exhibitionService = exhibitionService;
            _userService = userService;
            _emailSender = emailSender;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult StartTour()
        {
            return View();
        }

        public IActionResult EnterExhibition()
        {
            return View();
        }

        public IActionResult ShowExhibitionCompanyList(string filterParameters, int pagenumber = 1)
        {
            var model = new UserCompanyExhibitionViewModel();

            model.UserCompanies = getUserCompanyExhibition(model.UserCompanies, filterParameters);
            getPaginateResult(pagenumber, model);

            return View(model);
        }

        private List<UserCompanyExhibitionListViewModel> getUserCompanyExhibition(List<UserCompanyExhibitionListViewModel> model, string filterParameters)
        {
            var exhibitionList = _exhibitionService.GetAll().Where(a => a.IsDeleted == false && a.EndDate >= DateTime.Now && a.StartDate < DateTime.Now).AsEnumerable();

            var userList = _userService.GetAll().Include(a => a.Company).Include(a => a.Company.Plan).Where(a => a.IsApproved == true && a.IsConfirmed == true && a.IsDeleted == false && a.Company.PlanId != null && a.Company.PlanId != Guid.Empty).AsEnumerable();

            if (!string.IsNullOrEmpty(filterParameters))
                userList = userList.Where(a => a.CompanyName.ToLower().Contains(filterParameters.ToLower().Trim()));

            var userCompanyExhibition = userList.Join(exhibitionList, a => a.ExhibitionId, b => b.Id, (first, second) => new
            {
                UserId = first.Id,
                first.CreatedDate,
                CompanyTitle = first.CompanyName + " - " + "غرفه " + first.Company.Plan.Code,
                CompanyCode = first.Company.Code,
                ExhibitionTitle = second.Title
            });

            if (userCompanyExhibition.Any())
                model = Mapper.Map<List<UserCompanyExhibitionListViewModel>>(userCompanyExhibition);

            model = model.OrderByDescending(a => a.CreatedDate).ToList();

            return model;
        }

        private void getPaginateResult(int pageNumber, UserCompanyExhibitionViewModel model)
        {
            model.PaginateViewModel.PageSize = ItemCompanyCountPerPage;
            model.PaginateViewModel.Count = model.UserCompanies.Count();
            model.PaginateViewModel.CurrentPage = pageNumber;
            model.PaginateViewModel.TotalPages = (int)Math.Ceiling(decimal.Divide(model.PaginateViewModel.Count, ItemCompanyCountPerPage));
            model.PaginateViewModel.ShowPrevious = model.PaginateViewModel.CurrentPage > 1;
            model.PaginateViewModel.ShowNext = model.PaginateViewModel.CurrentPage < model.PaginateViewModel.TotalPages;
            model.UserCompanies = model.UserCompanies.Skip((model.PaginateViewModel.CurrentPage - 1) * ItemCompanyCountPerPage).Take(ItemCompanyCountPerPage).ToList();
        }
        #endregion

        #region Error
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Route("/error/404")]
        public IActionResult NotFoundPage()
        {
            string originalPath = "unknown";
            if (HttpContext.Items.ContainsKey("originalPath"))
            {
                originalPath = HttpContext.Items["originalPath"] as string;
            }
            return View();
        }
        #endregion

        #region Modal
        [HttpPost]
        public IActionResult ModalPattern(ModalViewModel model)
        {
            return View(model);
        }
        #endregion

        #region Ads Video
        public IActionResult CheckShowAdsVideo()
        {
            var cookieValue = GetCookiesValue(HttpContext, Encrypt("Show_Ads_Video"));

            if (string.IsNullOrEmpty(cookieValue))
            {
                SetCookie("Show_Ads_Video", "ads_video");
                return Json(new { success = true });
            }
            else
                return Json(new { success = false });
        }

        public IActionResult ShowAsdVideo()
        {
            return View();
        }
        #endregion
    }
}
