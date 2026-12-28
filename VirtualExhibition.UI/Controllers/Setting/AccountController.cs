using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Helper.Email;
using VirtualExhibition.UI.Helper.Entity;
using VirtualExhibition.UI.Helper.View;
using VirtualExhibition.UI.ViewModel.Core;
using VirtualExhibition.UI.ViewModel.Setting;

namespace VirtualExhibition.UI.Controllers.Setting
{
    public class AccountController : BaseController
    {
        private IUserService _userService;
        private IExhibitionService _exhibitionService;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderServices;
        private IEntityHelper _entityHelper;
        private readonly IOptions<AppSettings> _settings;
        private IUnitOfWork _uow;

        public AccountController(
            IUserService userService,
            IExhibitionService exhibitionService,
            IEmailSender emailSender,
            IViewRenderServices viewRenderServices,
            IEntityHelper entityHelper,
            IOptions<AppSettings> settings,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _exhibitionService = exhibitionService;
            _emailSender = emailSender;
            _viewRenderServices = viewRenderServices;
            _entityHelper = entityHelper;
            _settings = settings;
            _uow = uow;
        }

        #region Login
        public IActionResult Login(string returnUri)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user == null)
            {
                var model = new LoginViewModel();
                string reCaptchClientKey = _settings.Value.GoogleReCaptchaKey.ClientKey;
                model.GoogleRecaptchaResponse = reCaptchClientKey;
                if (!string.IsNullOrEmpty(returnUri))
                    model.ReturnUri = returnUri;
                return View(model);
            }
            else
                return Redirect(Url.Content("~/"));
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userService.GetAll().Where(a => (a.Email == model.Email || a.UserName == model.Email) && (a.IsApproved == true) && (a.UserType != UserType.Admin)).FirstOrDefaultAsync();
                if (user != null)
                {
                    string encryptPassword = Encrypt(model.Password);
                    if (encryptPassword == user.Password)
                    {
                        SetAuthoCookies(user);
                        if (!string.IsNullOrEmpty(model.ReturnUri) && Url.IsLocalUrl(model.ReturnUri))
                            return Json(new { success = true, message = "ورود با موفقیت انجام شد. خوش آمدید!", returnUri = model.ReturnUri });
                        else
                            return Json(new { success = true, message = "ورود با موفقیت انجام شد. خوش آمدید!", returnUri = "/Users/Management" });
                    }
                    else
                        return Json(new { success = false, message = "نام کاربری یا رمز عبور اشتباه است!" });
                }
                else
                    return Json(new { success = false, message = "نام کاربری یا رمز عبور اشتباه است!" });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        [Route("login/admin/UgSldUIEJ1aWxkZXIiLCJpYXQiOjE2MTUxMjQzODQsI")]
        public IActionResult AdminLogin()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user == null)
            {
                var model = new LoginViewModel();
                string reCaptchClientKey = _settings.Value.GoogleReCaptchaKey.ClientKey;
                model.GoogleRecaptchaResponse = reCaptchClientKey;
                return View(model);
            }
            else
                return Redirect(Url.Content("~/"));
        }

        [Route("login/admin/UgSldUIEJ1aWxkZXIiLCJpYXQiOjE2MTUxMjQzODQsI")]
        [HttpPost]
        public async Task<IActionResult> AdminLogin(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userService.GetAll().Where(a => (a.Email == model.Email || a.UserName == model.Email) && (a.IsConfirmed == true) && (a.UserType == UserType.Admin)).FirstOrDefaultAsync();
                if (user != null)
                {
                    string encryptPassword = Encrypt(model.Password);
                    if (encryptPassword == user.Password)
                    {
                        SetAuthoCookies(user);
                        if (!string.IsNullOrEmpty(model.ReturnUri) && Url.IsLocalUrl(model.ReturnUri))
                            return Json(new { success = true, message = "ورود با موفقیت انجام شد. خوش آمدید!", returnUri = model.ReturnUri });
                        else
                            return Json(new { success = true, message = "ورود با موفقیت انجام شد. خوش آمدید!", returnUri = "/Admin/Management" });
                    }
                    else
                        return Json(new { success = false, message = "نام کاربری یا رمز عبور اشتباه است!" });
                }
                else
                    return Json(new { success = false, message = "نام کاربری یا رمز عبور اشتباه است!" });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult SignOut()
        {
            ExpirCookie(HttpContext, "uS");
            ExpirCookie(HttpContext, "uL");
            ExpirCookie(HttpContext, "uT");
            ExpirCookie(HttpContext, "GuestUser");
            return RedirectToAction("Index", "Home");
        }

        public IActionResult CheckUserLogined()
        {
            var model = new CheckUserLoginedViewModel();
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                model.IsLogin = true;
                model.UserName = user.UserName;

                if (user.UserType == UserType.Admin)
                    model.AccountLink = "/Admin/Management";
                else
                    model.AccountLink = "/Users/Management";

            }
            return View(model);
        }
        #endregion

        #region Register
        public IActionResult Agreement(int exhibitionCode)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user == null)
            {
                var obj = _exhibitionService.GetAll().Where(a => a.Code == exhibitionCode && a.IsDeleted == false).FirstOrDefault();
                if (obj != null)
                {
                    if (obj.EndDate > DateTime.Now && obj.StartDate < DateTime.Now)
                    {
                        var cookieValues = _entityHelper.GetCookiesValue(HttpContext, "exhibition_agreement_" + obj.Title);
                        if (!(string.IsNullOrEmpty(cookieValues)) && cookieValues == obj.Title)
                            return RedirectToAction("Register", "Account", new { exhibitionCode = obj.Code });
                        else
                        {
                            var model = Mapper.Map<AgreementViewModel>(obj);
                            return View(model);
                        }
                    }
                    else
                        return RedirectToAction("List", "Exhibition");
                }
                else
                    return RedirectToAction("NotFoundPage", "Home");
            }
            else
                return Redirect(Url.Content("~/"));
        }

        [HttpPost]
        public async Task<IActionResult> Agreement(AgreementViewModel model)
        {
            var obj = await _exhibitionService.GetAll().Where(a => a.Code == model.Code && a.IsDeleted == false && a.EndDate > DateTime.Now && a.StartDate < DateTime.Now).FirstOrDefaultAsync();
            if (obj != null)
            {
                SetCookie("exhibition_agreement_" + obj.Title, obj.Title);
                return RedirectToAction("Register", "Account", new { exhibitionCode = model.Code });
            }
            else
                return RedirectToAction("NotFoundPage", "Home");

        }

        public IActionResult Register(int exhibitionCode)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user == null)
            {
                var obj = _exhibitionService.GetAll().Where(a => a.Code == exhibitionCode && a.IsDeleted == false && a.EndDate > DateTime.Now && a.StartDate < DateTime.Now).FirstOrDefault();
                if (obj != null)
                {
                    var cookieValues = _entityHelper.GetCookiesValue(HttpContext, "exhibition_agreement_" + obj.Title);
                    if (!(string.IsNullOrEmpty(cookieValues)) && cookieValues == obj.Title)
                    {
                        var model = new RegisterViewModel();
                        model.ExhibitionCode = exhibitionCode;
                        model.ExhibitionTitle = obj.Title;
                        model.ExhibitionId = obj.Id;
                        string reCaptchClientKey = _settings.Value.GoogleReCaptchaKey.ClientKey;
                        model.GoogleRecaptchaResponse = reCaptchClientKey;
                        setUserCode(model);
                        return View(model);
                    }
                    else
                        return RedirectToAction("Agreement", "Account", new { exhibitionCode = exhibitionCode });
                }
                else
                    return RedirectToAction("NotFoundPage", "Home");
            }
            else
                return Redirect(Url.Content("~/"));
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = Mapper.Map<User>(model);
                obj.CreatedDate = DateTime.Now;
                obj.UserType = UserType.User;
                obj.Password = Encrypt(obj.Password);
                ExpirCookie(HttpContext, "exhibition_agreement_" + model.ExhibitionTitle);
                _userService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = "تبریک! ثبت نام با موفقیت انجام شد. پس از بررسی نتیجه درخواست برای شما ایمیل خواهد شد!" });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Other Function
        public JsonResult CheckUserName(string username)
        {
            var userNameExist = _userService.GetAll().Where(a => a.UserName == username).SingleOrDefault();
            if (userNameExist != null)
                return Json(false);
            else
                return Json(true);
        }

        public JsonResult CheckMobile(string mobile)
        {
            var mobileExist = _userService.GetAll().Where(a => a.Mobile == mobile).SingleOrDefault();
            if (mobileExist != null)
                return Json(false);
            else
                return Json(true);
        }

        public JsonResult CheckEmail(string email)
        {
            var emailExist = _userService.GetAll().Where(a => a.Email == email).SingleOrDefault();
            if (emailExist != null)
                return Json(false);
            else
                return Json(true);
        }

        private void SetAuthoCookies(User user)
        {
            SetCookie("uS", "virtualexhibition_userislogined");
            SetCookie("uL", user.UserName);
            SetCookie("uT", user.UserType.ToString());
        }

        private void setUserCode(RegisterViewModel model)
        {
            var existCode = _userService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
                model.Code = _userService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
            else
                model.Code = 1;
        }
        #endregion
    }
}