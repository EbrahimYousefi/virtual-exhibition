using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.Attributes;
using VirtualExhibition.UI.Controllers;
using VirtualExhibition.UI.ViewModel.Core;
using static VirtualExhibition.UI.Attributes.AuthorizationAttribute;

namespace VirtualExhibition.UI.Areas.Admin.Controllers.Management
{
    [Authorization(Type = AuthorizationType.Admin)]
    [Area("Admin")]
    public class ManagementController : BaseController
    {
        private IUserService _userService;
        private IDocumentService _documentService;
        public ManagementController(
             IUserService userService,
             IDocumentService documentService,
             IHttpContextAccessor httpContextAccessor) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _documentService = documentService;
        }

        #region Index
        public IActionResult Index()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = Mapper.Map<UserInformationViewModel>(user);
                loadUserProfileImage(model);
                return View(model);
            }

            return RedirectToAction("Login", "Account", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        private void loadUserProfileImage(UserInformationViewModel model)
        {
            var userProfileImage = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProfileImage).FirstOrDefault();
            if (userProfileImage != null)
                model.ProfilePhoto = Mapper.Map<DocumentViewModel>(userProfileImage);
        }
        #endregion
    }
}
