using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.Attributes;
using VirtualExhibition.UI.Controllers;
using VirtualExhibition.UI.Helper.Documents;
using VirtualExhibition.UI.Helper.Entity;
using static VirtualExhibition.UI.Attributes.AuthorizationAttribute;

namespace VirtualExhibition.UI.Areas.Users.Controllers.Setting
{
    [Authorization(Type = AuthorizationType.User)]
    [Area("Users")]
    public class AccountController : BaseController
    {
        private IUserService _userService;
        private IEntityHelper _entityHelper;
        private IDocumentHelper _documentHelper;
        private IDocumentService _documentService;
        private IUnitOfWork _uow;
        public AccountController(
             IUserService userService,
             IEntityHelper entityHelper,
             IDocumentHelper documentHelper,
             IDocumentService documentService,
             IUnitOfWork uow,
             IHttpContextAccessor httpContextAccessor) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _entityHelper = entityHelper;
            _documentHelper = documentHelper;
            _documentService = documentService;
            _uow = uow;
        }

        #region Index
        public IActionResult Profile()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = Mapper.Map<UserViewModel>(user);
                return View(model);
            }

            return RedirectToAction("Login", "Acount", new { Area = "" });
        }

        public IActionResult EditInformation()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = Mapper.Map<UserViewModel>(user);
                model.Password = Decrypt(model.Password);
                model.ConfirmPassword = model.Password;
                return View(model);
            }
            return Json(new { success = false, message = "کاربر پیدا نشد!" });
        }

        [HttpPost]
        public IActionResult EditInformation(UserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _userService.GetById(model.Id);
                model.Password = Encrypt(model.Password);
                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = "اطلاعات با موفقیت ویرایش شد" });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult ChangePassword()
        {
            var model = new ChangePasswordViewModel();
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                model.UserId = user.Id;
                return View(model);
            }
            return Json(new { success = false, message = "کاربر پیدا نشد" });
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _userService.GetById(model.UserId);
                model.OldPassword = Encrypt(model.OldPassword);
                model.NewPassword = Encrypt(model.NewPassword);
                if (obj.Password == model.OldPassword)
                {
                    if (obj.Password != model.NewPassword)
                    {
                        obj.Password = model.NewPassword;
                        _uow.Save();
                        return Json(new { success = true, message = "رمز عبور با موفقیت ویرایش شد" });
                    }
                    else
                        return Json(new { success = false, message = "رمز عبور جدید با قبلی یک مقدار دارد! لطفا رمز عبور متفاوتی وارد کنید" });
                }
                else
                    return Json(new { success = false, message = "رمز عبور قبلی اشتباه است!" });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion
    }
}
