using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Email;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.Attributes;
using VirtualExhibition.UI.Controllers;
using VirtualExhibition.UI.Helper.Email;
using VirtualExhibition.UI.Helper.Entity;
using VirtualExhibition.UI.Helper.View;
using static VirtualExhibition.UI.Attributes.AuthorizationAttribute;

namespace VirtualExhibition.UI.Areas.Admin.Controllers.Setting
{
    [Authorization(Type = AuthorizationType.Admin)]
    [Area("Admin")]
    public class UserController : BaseController
    {
        private IUserService _userService;
        private IExhibitionService _exhibitionService;
        private ICompanyService _companyService;
        private IEntityHelper _entityHelper;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderServices;
        private IUnitOfWork _uow;
        public UserController(
            IUserService userService,
            IExhibitionService exhibitionService,
            ICompanyService companyService,
            IEntityHelper entityHelper,
            IEmailSender emailSender,
            IViewRenderServices viewRenderServices,
            IUnitOfWork uow)
        {
            _userService = userService;
            _exhibitionService = exhibitionService;
            _companyService = companyService;
            _entityHelper = entityHelper;
            _emailSender = emailSender;
            _viewRenderServices = viewRenderServices;
            _uow = uow;
        }

        #region Index
        public IActionResult Index(Guid? exhibitionId)
        {
            return View(model: exhibitionId);
        }

        public async Task<IActionResult> List(Guid? exhibitionId, int pageNumber = 1, string filterParameters = null)
        {
            var usersList = _userService.GetAll();

            if (exhibitionId != null && exhibitionId != Guid.Empty)
                usersList = usersList.Where(a => a.ExhibitionId == exhibitionId && a.IsApproved == true && a.IsConfirmed == true);

            if (!string.IsNullOrEmpty(filterParameters))
            {
                usersList = userFilter(filterParameters, usersList);
            }
            var pagesCount = await getPagesCount(usersList);
            usersList = usersList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderBy(c => c.UserName);
            var result = Mapper.Map<List<UserViewModelList>>(usersList);
            var awroGridNuilder = new Agrin2GridBuilder<UserViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private IQueryable<User> userFilter(string textSearch, IQueryable<User> result)
        {
            result = result.Where(c => c.UserName.ToLower().Contains(textSearch.ToLower())
                                     || c.CompanyName.ToLower().Contains(textSearch.ToLower())
                                     || c.CEOName.ToLower().Contains(textSearch.ToLower())
                                     || c.CEONationalCode.ToLower().Contains(textSearch.ToLower())
                                     || c.BoardName.ToLower().Contains(textSearch.ToLower())
                                     || c.Mobile.ToLower().Contains(textSearch.ToLower())
                                     || c.Email.ToLower().Contains(textSearch.ToLower())
                                     || c.UserName.ToLower().Contains(textSearch.ToLower())
                                     || c.Mobile.ToLower().Contains(textSearch.ToLower())
                                     || c.Tell.ToLower().Contains(textSearch.ToLower()));
            return result;
        }

        private async Task<int> getPagesCount(IQueryable<User> usersList)
        {
            var userCount = await usersList.CountAsync();
            var pagesCount = userCount / ElementsCountPerPage + (userCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new UserViewModel();
            loadUserType(model);
            setUserCode(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(UserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existUserName = _userService.GetAll().Where(a => a.UserName == model.UserName).FirstOrDefault();
                if (existUserName != null)
                    return Json(new { success = false, message = "نام کاربری تکراری است" });

                var existMobile = _userService.GetAll().Where(a => a.Mobile == model.Mobile).FirstOrDefault();
                if (existMobile != null)
                    return Json(new { success = false, message = "موبایل تکراری است" });

                var existEmail = _userService.GetAll().Where(a => a.Email == model.Email).FirstOrDefault();
                if (existEmail != null)
                    return Json(new { success = false, message = "ایمیل تکراری است" });

                var obj = Mapper.Map<User>(model);
                obj.Password = Encrypt(obj.Password);
                obj.IsApproved = true;
                _userService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = "کاربر مورد نظر با موفقیت ثبت شد" });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _userService.GetById(id);
            var model = Mapper.Map<UserViewModel>(obj);
            model.Password = Decrypt(model.Password);
            model.ConfirmPassword = model.Password;
            model.IsEdit = true;
            model.CurrentUserName = model.UserName;
            model.CurrentMobile = model.Mobile;
            model.CurrentEmail = model.Email;
            loadUserType(model);
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(UserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _userService.GetById(model.Id);

                Mapper.Map(model, obj);

                var existUserName = _userService.GetAll().Where(a => a.UserName == model.UserName).FirstOrDefault();
                if (existUserName != null && existUserName.UserName != model.CurrentUserName)
                    return Json(new { success = false, message = "نام کاربری تکراری است" });

                var existMobile = _userService.GetAll().Where(a => a.Mobile == model.Mobile).FirstOrDefault();
                if (existMobile != null && existMobile.Mobile != model.CurrentMobile)
                    return Json(new { success = false, message = "موبایل تکراری است" });

                var existEmail = _userService.GetAll().Where(a => a.Email == model.Email).FirstOrDefault();
                if (existEmail != null && existEmail.Email != model.CurrentEmail)
                    return Json(new { success = false, message = "ایمیل تکراری است" });

                obj.Password = Encrypt(obj.Password);
                obj.IsConfirmed = true;
                _uow.Save();
                return Json(new { success = true, message = "کاربر با موفقیت ویرایش شد" });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _userService.GetById(id);
            if (obj != null)
            {
                deleteUserCompany(obj);
                _entityHelper.DeleteAllDocuments(obj.Id, obj.Code, "User");
                _userService.Delete(obj);
                _uow.Save();
                return Json(new { success = true, message = "کاربر با موفقیت حذف شد" });
            }
            else
                return Json(new { success = false, message = "کاربر مورد نظر قابل حذف نمی باشد" });

        }

        private void deleteUserCompany(User obj)
        {
            var userCompany = _companyService.GetAll().Where(a => a.UserId == obj.Id).FirstOrDefault();
            if (userCompany != null)
            {
                _entityHelper.DeleteAllDocuments(userCompany.Id, userCompany.Code, "Company");
                _companyService.Delete(userCompany);
            }
        }
        #endregion

        #region User Request
        public IActionResult UserRequest(bool inHome)
        {
            return View(model: inHome);
        }

        public async Task<IActionResult> UserRequestList( int pageNumber = 1, string filterParameters = null)
        {
            var usersList = _userService.GetAll().Include(a => a.Exhibition).Where(a => a.IsApproved != true);

            if (!string.IsNullOrEmpty(filterParameters))
            {
                usersList = userFilter(filterParameters, usersList);
            }
            var pagesCount = await getPagesCount(usersList);
            usersList = usersList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<UserRequestViewModelList>>(usersList);
            var awroGridNuilder = new Agrin2GridBuilder<UserRequestViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        public IActionResult UserRequestDetails(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
            {
                var model = Mapper.Map<UserRequestViewModel>(user);
                var exhibition = _exhibitionService.GetById((Guid)user.ExhibitionId);
                model.ExhibitionTitle = exhibition.Title;
                return View(model);
            }
            else
                return Json(new { success = false });
        }

        public IActionResult AcceptUserRequest(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
            {
                user.IsApproved = true;
                setAcceptUserRequestEmail(user);
                _uow.Save();
                return Json(new { success = true, message = "درخواست کاربر تایید شد" });
            }
            else
                return Json(new { success = false, message = "خطایی روی داده است!" });
        }

        public IActionResult RejectUserRequest(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
            {
                _entityHelper.DeleteAllDocuments(user.Id, user.Code, "User");
                _userService.Delete(user);
                _uow.Save();
                return Json(new { success = true, message = "درخواست کاربر رد شد" });
            }
            else
                return Json(new { success = false, message = "خطایی روی داده است!" });
        }

        private void setAcceptUserRequestEmail(User user)
        {
            var callBackUrl = Url.Action("Index", "Management", values: new { Area = "Users" }, protocol: Request.Scheme);
            var exhibition = _exhibitionService.GetById((Guid)user.ExhibitionId);

            var model = new AcceptUserRequestEmailViewModel
            {
                UserName = user.UserName,
                Email = user.Email,
                PageLink = callBackUrl,
                Password = Decrypt(user.Password),
                CompanyName = user.CompanyName,
                ExhibitionTitle = exhibition.Title
            };

            sendAcceptUserRequestEmail(model);
        }

        private void sendAcceptUserRequestEmail(AcceptUserRequestEmailViewModel model)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("AcceptUserRequestEmail", model);
            _emailSender.SendEmailAsync(model.Email, "تایید درخواست ثبت نام در رویداد", viewHtml);
        }
        #endregion

        #region Other Function
        private void setUserCode(UserViewModel model)
        {
            var existCode = _userService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
                model.Code = _userService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
            else
                model.Code = 1;
        }

        private static void loadUserType(UserViewModel model)
        {
            model.UserTypeList = ListHelper.GetEnumItems<UserType>(withSelecteItems: true);
        }

        public IActionResult ShowUserList(Guid id)
        {
            return View(model: id);
        }
        #endregion
    }
}
