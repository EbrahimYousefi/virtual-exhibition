using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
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
using VirtualExhibition.UI.Helper.Documents;
using VirtualExhibition.UI.Helper.Entity;
using static VirtualExhibition.UI.Attributes.AuthorizationAttribute;

namespace VirtualExhibition.UI.Areas.Users.Controllers.Commudity
{
    [Authorization(Type = AuthorizationType.User)]
    [Area("Users")]
    public class CompanyController : BaseController
    {
        private IUserService _userService;
        private ICompanyService _companyService;
        private IExhibitionService _exhibitionService;
        private IPlanService _planService;
        private IPaymentSevice _paymentSevice;
        private IEntityHelper _entityHelper;
        private IDocumentHelper _documentHelper;
        private IDocumentService _documentService;
        private IUnitOfWork _uow;
        public CompanyController(
            IUserService userService,
            ICompanyService companyService,
            IExhibitionService exhibitionService,
            IPlanService planService,
            IPaymentSevice paymentSevice,
            IEntityHelper entityHelper,
            IDocumentHelper documentHelper,
            IDocumentService documentService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _companyService = companyService;
            _exhibitionService = exhibitionService;
            _paymentSevice = paymentSevice;
            _planService = planService;
            _entityHelper = entityHelper;
            _documentHelper = documentHelper;
            _documentService = documentService;
            _uow = uow;
        }

        #region Create/Edit
        public IActionResult Create(Guid exhibitionId)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            var exhibition = _exhibitionService.GetById(exhibitionId);
            if (exhibition != null && user.ExhibitionId == exhibition.Id)
            {
                bool isValid = true;

                if (exhibition.ExhibitionType == ExhibitionType.OnlinePayment)
                {
                    var payment = _paymentSevice.GetAll().Where(a => a.ExhibitionId == exhibition.Id && a.UserId == CurrentUser.UserId && a.PaymentStatus == PaymentStatus.Success).FirstOrDefault();
                    if (payment == null)
                        isValid = false;

                }
                if (isValid)
                {
                    var company = _companyService.GetAll().Where(a => a.UserId == CurrentUser.UserId).FirstOrDefault();
                    if (company == null)
                    {
                        var model = new CompanyViewModel();
                        model.UserId = CurrentUser.UserId;
                        setCompanyCode(model);
                        loadDocuments(model, false);
                        return View(model);
                    }
                    else
                        return RedirectToAction("Edit", "Company", new { Area = "Users", id = company.Id });
                }
                else
                    return RedirectToAction("Index", "Management", new { Area = "Users" });
            }
            else
                return RedirectToAction("Index", "Management", new { Area = "Users" });
        }

        [HttpPost]
        public IActionResult Create(CompanyViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _userService.GetById(model.UserId);

                var exhibition = _exhibitionService.GetById((Guid)user.ExhibitionId);
                bool isValid = true;

                if (exhibition.ExhibitionType == ExhibitionType.OnlinePayment)
                {
                    var payment = _paymentSevice.GetAll().Where(a => a.ExhibitionId == exhibition.Id && a.UserId == CurrentUser.UserId && a.PaymentStatus == PaymentStatus.Success).FirstOrDefault();
                    if (payment == null)
                        isValid = false;
                }
                if (isValid)
                {
                    if (model.DefaultImage == null || model.DefaultImage.Base64Content == null)
                        return Json(new { success = false, message = " درج لوگوی شرکت الزامی است، لطفا درج شود" });

                    user.IsConfirmed = true;

                    var obj = Mapper.Map<Company>(model);
                    _entityHelper.UploadGalleryDocument(model.Attachments, model.Id, model.Code, "Company", DocumentType.File);
                    _entityHelper.UploadGalleryDocument(model.Gallery, model.Id, model.Code, "Company", DocumentType.GalleryImage);
                    _entityHelper.UploadDefaultDocument(model.DefaultImage, model.Id, model.Code, "Company", DocumentType.CompanyLogo);
                    _entityHelper.UploadDefaultDocument(model.AudioFile, model.Id, model.Code, "Company", DocumentType.Audio);

                    obj.CreatedDate = DateTime.Now;
                    _companyService.Add(obj);
                    _uow.Save();

                    return Json(new { success = true, message = "اطلاعات شرکت شما با موفقیت ثبت شد" });
                }
                else
                    return RedirectToAction("Index", "Management", new { Area = "Users" });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _companyService.GetById(id);
            if (obj.UserId == CurrentUser.UserId)
            {
                var model = Mapper.Map<CompanyViewModel>(obj);
                loadDocuments(model, true);
                return View("Create", model);
            }
            else
                return RedirectToAction("Index", "Management", new { Area = "Users" });
        }

        [HttpPost]
        public IActionResult Edit(CompanyViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.DefaultImage == null || model.DefaultImage.Base64Content == null)
                    return Json(new { success = false, message = " درج لوگوی شرکت الزامی است، لطفا درج شود" });

                var obj = _companyService.GetById(model.Id);
                Mapper.Map(model, obj);
                _entityHelper.UpdateGalleryDocument(model.Attachments, model.Id, model.Code, "Company", DocumentType.File);
                _entityHelper.UpdateGalleryDocument(model.Gallery, model.Id, model.Code, "Company", DocumentType.GalleryImage);
                _entityHelper.UpdateDefaultDocument(model.DefaultImage, model.Id, model.Code, "Company", DocumentType.CompanyLogo, "Orginal");
                _entityHelper.UpdateDefaultDocument(model.AudioFile, model.Id, model.Code, "Company", DocumentType.Audio, "Audio");

                _uow.Save();
                return Json(new { success = true, message = "اطلاعات شرکت شما موفقیت ویرایش شد" });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult ViewPlanEnvironment(int code)
        {
            var plan = _planService.GetByCode(code);
            if (plan != null)
            {
                var model = Mapper.Map<PlanViewModel>(plan);

                var company = _companyService.GetCompanyByUser(CurrentUser.UserId);

                if (company.PlanId != null && company.PlanId != Guid.Empty)
                    if (company.PlanId == plan.Id)
                        model.IsCurrentPlan = true;

                return View(model);
            }
            else
                return RedirectToAction("SelectPlan", "Company", new { Area = "Users" });
        }

        public IActionResult SelectPlan()
        {
            var company = _companyService.GetCompanyByUser(CurrentUser.UserId);

            if (company != null)
            {
                var model = new SelectPlanViewModel();

                if (company.PlanId != null && company.PlanId != Guid.Empty)
                {
                    var plan = _planService.GetById((Guid)company.PlanId);
                    model.Plan = Mapper.Map<PlanViewModel>(plan);
                }

                model.PlansList = loadPlanList();

                return View(model);
            }
            else
                return RedirectToAction("Index", "Management", new { Area = "Users" });
        }

        [HttpPost]
        public IActionResult SelectPlan(Guid planId)
        {
            var plan = _planService.GetById(planId);
            if (plan != null)
            {
                var company = _companyService.GetCompanyByUser(CurrentUser.UserId);
                if (company != null)
                {
                    company.PlanId = plan.Id;
                    _uow.Save();
                    return Json(new { success = true, message = plan.Title + " با موفقیت به شما اختصاص داده شد " });
                }
                else
                    return RedirectToAction("Index", "Management", new { Area = "Users" });
            }
            else
                return RedirectToAction("SelectPlan", "Company", new { Area = "Users" });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _companyService.GetById(id);
            if (obj != null)
            {
                _entityHelper.DeleteAllDocuments(obj.Id, obj.Code, "Company");
                _companyService.Delete(obj);
                _uow.Save();
                return Json(new { success = true, message = "حذف با موفقیت انجام شد" });
            }
            else
                return Json(new { success = false, message = "شرکت مورد نظر قابل حذف نمی باشد" });
        }
        #endregion

        #region Other Function
        private void setCompanyCode(CompanyViewModel model)
        {
            var existCode = _companyService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
                model.Code = _companyService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
            else
                model.Code = 10001;
        }

        protected void loadDocuments(CompanyViewModel model, bool editMode)
        {
            if (editMode)
            {
                var defaultDocument = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.CompanyLogo).FirstOrDefault();
                if (defaultDocument != null)
                {
                    model.DefaultImage = new FileUploadViewModel(defaultDocument);
                    model.DefaultImage.Base64Content = _documentHelper.ReadBase64Content(model.Code, model.DefaultImage.EntityName, model.DefaultImage.FileName, "Orginal");
                }
                else
                    model.DefaultImage = new FileUploadViewModel();

                var audioDocument = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.Audio).FirstOrDefault();
                if (audioDocument != null)
                {
                    model.AudioFile = new FileUploadViewModel(audioDocument);
                    model.AudioFile.Base64Content = _documentHelper.ReadBase64Content(model.Code, model.AudioFile.EntityName, model.AudioFile.FileName, "Audio");
                }
                else
                    model.AudioFile = new FileUploadViewModel();

                var documentsList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.File).AsEnumerable();
                if (documentsList.Any())
                {
                    model.Attachments = new MultiFileUploadViewModel(documentsList.AsEnumerable());
                    foreach (var item in model.Attachments.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.Attachments = new MultiFileUploadViewModel();

                var galleryList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.GalleryImage).AsEnumerable();
                if (galleryList.Any())
                {
                    model.Gallery = new MultiFileUploadViewModel(galleryList.AsEnumerable());
                    foreach (var item in model.Gallery.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.Gallery = new MultiFileUploadViewModel();
            }
            else
            {
                model.Attachments = new MultiFileUploadViewModel();
                model.Gallery = new MultiFileUploadViewModel();
            }
        }

        private List<PlanViewModel> loadPlanList()
        {
            var planList = _planService.GetAll().OrderBy(a => a.Code).AsQueryable();
            var model = Mapper.Map<List<PlanViewModel>>(planList);

            return model;
        }
        #endregion
    }
}