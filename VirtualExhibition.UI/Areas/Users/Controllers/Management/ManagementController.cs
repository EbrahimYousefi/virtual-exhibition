using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.Attributes;
using VirtualExhibition.UI.Controllers;
using VirtualExhibition.UI.Helper.Entity;
using VirtualExhibition.UI.ViewModel.Core;
using static VirtualExhibition.UI.Attributes.AuthorizationAttribute;

namespace VirtualExhibition.UI.Areas.Users.Controllers.Management
{
    [Authorization(Type = AuthorizationType.User)]
    [Area("Users")]
    public class ManagementController : BaseController
    {
        private IUserService _userService;
        private ICompanyService _companyService;
        private IExhibitionService _exhibitionService;
        private IPaymentSevice _paymentSevice;
        private IDocumentService _documentService;
        private IEntityHelper _entityHelper;
        public ManagementController(
             IUserService userService,
             ICompanyService companyService,
             IExhibitionService exhibitionService,
             IPaymentSevice paymentSevice,
             IDocumentService documentService,
             IEntityHelper entityHelper,
             IHttpContextAccessor httpContextAccessor) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _companyService = companyService;
            _exhibitionService = exhibitionService;
            _paymentSevice = paymentSevice;
            _documentService = documentService;
            _entityHelper = entityHelper;
        }

        #region Index
        public IActionResult Index()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = Mapper.Map<UserInformationViewModel>(user);
                loadUserCompany(model);
                laodUserExhibition(model);
                loadUserCompanyLogo(model);
                return View(model);
            }

            return RedirectToAction("Login", "Account", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        private void loadUserCompany(UserInformationViewModel model)
        {
            var company = _companyService.GetAll().Where(a => a.UserId == model.Id).FirstOrDefault();
            if (company != null)
            {
                model.CompanyId = company.Id;
                model.HasCompany = true;
                model.CompanyCode = company.Code;

                if (company.PlanId != null && company.PlanId != Guid.Empty)
                    model.HasPlan = true;
            }
        }

        private void laodUserExhibition(UserInformationViewModel model)
        {
            var exhibition = _exhibitionService.GetById(model.ExhibitionId);
            model.ExhibitionTitle = exhibition.Title;
            model.ExhibitionCode = exhibition.Code;
        }

        private void loadUserCompanyLogo(UserInformationViewModel model)
        {
            var userProfileImage = _documentService.GetAll().Where(c => c.RelatedId == model.CompanyId && c.DocumentType == DocumentType.CompanyLogo).FirstOrDefault();
            if (userProfileImage != null)
                model.ProfilePhoto = Mapper.Map<DocumentViewModel>(userProfileImage);
        }

        public IActionResult CheckUserCompany()
        {
            var model = new UserCompanyViewModel();
            model.ExhibitionId = (Guid)_userService.GetById(CurrentUser.UserId).ExhibitionId;

            var company = _companyService.GetAll().Where(a => a.UserId == CurrentUser.UserId).FirstOrDefault();

            if (company != null)
            {
                model.CompanyId = company.Id;
                model.HasCompany = true;
            }

            return View(model);
        }

        public IActionResult LoadExhibition(Guid userId)
        {
            var user = _userService.GetById(userId);
            var exhibition = _exhibitionService.GetById((Guid)user.ExhibitionId);
            var company = _companyService.GetAll().Where(a => a.UserId == user.Id).FirstOrDefault();

            var model = Mapper.Map<CompanyExhibitionDetailsViewModel>(exhibition);

            model.CoverImage = _entityHelper.GetCoverImage("Exhibition", exhibition.Id, DocumentType.CoverImage);

            model.CompanyName = user.CompanyName;

            if (company != null)
            {
                model.CompanyId = company.Id;
                model.HasCompany = true;
            }

            if (exhibition.ExhibitionType == ExhibitionType.OnlinePayment)
            {
                var payment = _paymentSevice.GetAll().Where(a => a.ExhibitionId == exhibition.Id && a.UserId == user.Id && a.PaymentStatus == PaymentStatus.Success).FirstOrDefault();
                if (payment != null)
                {
                    model.PaymentId = payment.Id;
                    model.PaymentStatus = payment.PaymentStatus;
                    model.HasPayment = true;
                }
            }

            return View(model);
        }

        public IActionResult CheckExhibitionPayment(Guid exhibitionId)
        {
            var exhibition = _exhibitionService.GetById(exhibitionId);
            if (exhibition != null)
            {
                if (exhibition.ExhibitionType == ExhibitionType.Free)
                    return Json(new { success = true });
                else
                {
                    var payment = _paymentSevice.GetAll().Where(a => a.ExhibitionId == exhibition.Id && a.UserId == CurrentUser.UserId && a.PaymentStatus == PaymentStatus.Success).FirstOrDefault();
                    if (payment != null)
                        return Json(new { success = true });
                    else
                        return Json(new { success = false, message = "هزینه رویداد پرداخت نشده است! لطفا ابتدا پرداخت را انجام دهید سپس اطلاعات شرکت را تکمیل کنید" });
                }
            }
            else
                return Json(new { success = false, message = "خطایی رویی داده است. مجددا اقدام کنید" });
        }

        public IActionResult CheckAddJobOpportunity()
        {
            var model = new UserCompanyViewModel();

            model.ExhibitionId = (Guid)_userService.GetById(CurrentUser.UserId).ExhibitionId;

            var company = _companyService.GetAll().Where(a => a.UserId == CurrentUser.UserId).FirstOrDefault();

            if (company != null && company.PlanId != null && company.PlanId != Guid.Empty)
            {
                model.CompanyId = company.Id;
                model.HasCompany = true;
            }

            return View(model);
        }
        #endregion
    }
}