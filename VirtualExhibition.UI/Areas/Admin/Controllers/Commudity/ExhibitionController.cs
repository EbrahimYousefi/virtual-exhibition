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
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.Attributes;
using VirtualExhibition.UI.Controllers;
using VirtualExhibition.UI.Helper.DateTimes;
using VirtualExhibition.UI.Helper.Documents;
using VirtualExhibition.UI.Helper.Entity;
using static VirtualExhibition.UI.Attributes.AuthorizationAttribute;

namespace VirtualExhibition.UI.Areas.Admin.Controllers.Commudity
{
    [Authorization(Type = AuthorizationType.Admin)]
    [Area("Admin")]
    public class ExhibitionController : BaseController
    {
        private IExhibitionService _exhibitionService;
        private IDocumentService _documentService;
        private IEntityHelper _entityHelper;
        private IDocumentHelper _documentHelper;
        private IUnitOfWork _uow;
        public ExhibitionController(
            IExhibitionService exhibitionService,
            IDocumentService documentService,
            IEntityHelper entityHelper,
            IDocumentHelper documentHelper,
            IUnitOfWork uow)
        {
            _exhibitionService = exhibitionService;
            _documentService = documentService;
            _entityHelper = entityHelper;
            _documentHelper = documentHelper;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var exhibitionList = _exhibitionService.GetAll();

            if (!string.IsNullOrEmpty(filterParameters))
            {
                exhibitionList = exhibitionFilter(filterParameters, exhibitionList);
            }

            var pagesCount = await getPagesCount(exhibitionList);
            exhibitionList = exhibitionList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<ExhibitionViewModelList>>(exhibitionList);

            ConvertDate convertDate = new ConvertDate();
            result = result.Select(c => { c.PersianStartDate = convertDate.ConvertMiladiToShamsi(c.StartDate, "dd MMMM yyyy"); return c; }).ToList();
            result = result.Select(c => { c.PersianEndDate = convertDate.ConvertMiladiToShamsi(c.EndDate, "dd MMMM yyyy"); return c; }).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<ExhibitionViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Exhibition> exhibitionFilter(string filterParameters, IQueryable<Exhibition> exhibitionList)
        {
            exhibitionList = exhibitionList.Where(c => c.Title.ToLower().Contains(filterParameters.ToLower())
                                        || c.Subject.ToLower().Contains(filterParameters.ToLower())
                                        || c.Description.ToLower().Contains(filterParameters.ToLower()));
            return exhibitionList;
        }

        private async Task<int> getPagesCount(IQueryable<Exhibition> exhibitionList)
        {
            var clusterCount = await exhibitionList.CountAsync();
            var pagesCount = clusterCount / ElementsCountPerPage + (clusterCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new ExhibitionViewModel();
            setExhibitionCode(model);
            loadExhibitionType(model);
            loadDocuments(model, false);
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(ExhibitionViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.DefaultImage == null || model.DefaultImage.Base64Content == null)
                    return Json(new { success = false, message = " پوستر برای درج رویداد الزامی است، لطفا درج شود" });

                if (model.ExhibitionType == ExhibitionType.OnlinePayment && model.Price <= 0)
                    return Json(new { success = false, message = " قیمت رویداد باید درج شود" });

                ConvertDate convertDate = new ConvertDate();
                model.StartDate = convertDate.ConvertShamsiToMiladi(model.PersianStartDate);
                model.EndDate = convertDate.ConvertShamsiToMiladi(model.PersianEndDate);

                if (model.StartDate >= model.EndDate)
                    return Json(new { success = false, message = "تاریخ پایان رویداد باید بعد از تاریخ شروع آن باشد" });

                var obj = Mapper.Map<Exhibition>(model);
                _entityHelper.UploadDefaultDocument(model.DefaultImage, model.Id, model.Code, "Exhibition");
                obj.CreatedDate = DateTime.Now;
                _exhibitionService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = "رویداد مورد نظر با موفقیت اضافه شد" });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _exhibitionService.GetById(id);
            var model = Mapper.Map<ExhibitionViewModel>(obj);
            model.IsEdit = true;

            ConvertDate convertDate = new ConvertDate();
            model.PersianStartDate = convertDate.ConvertMiladiToShamsi(model.StartDate, "yyyy/MM/dd");
            model.PersianEndDate = convertDate.ConvertMiladiToShamsi(model.EndDate, "yyyy/MM/dd");

            loadExhibitionType(model);
            loadDocuments(model, true);
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(ExhibitionViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.DefaultImage == null || model.DefaultImage.Base64Content == null)
                    return Json(new { success = false, message = " پوستر برای رویداد مورد نظر الزامی است، لطفا درج شود" });

                if (model.ExhibitionType == ExhibitionType.OnlinePayment && model.Price <= 0)
                    return Json(new { success = false, message = " قیمت رویداد باید درج شود" });

                ConvertDate convertDate = new ConvertDate();
                model.StartDate = convertDate.ConvertShamsiToMiladi(model.PersianStartDate);
                model.EndDate = convertDate.ConvertShamsiToMiladi(model.PersianEndDate);

                if (model.StartDate >= model.EndDate)
                    return Json(new { success = false, message = "تاریخ پایان رویداد باید بعد از تاریخ شروع آن باشد" });

                var obj = _exhibitionService.GetById(model.Id);
                Mapper.Map(model, obj);
                _entityHelper.UpdateDefaultDocument(model.DefaultImage, model.Id, model.Code, "Exhibition");
                _uow.Save();
                return Json(new { success = true, message = "رویداد مورد نظر با موفقیت ویرایش شد" });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _exhibitionService.GetById(id);
            if (obj != null)
            {
                _entityHelper.DeleteAllDocuments(obj.Id, obj.Code, "Exhibition");
                _exhibitionService.Delete(obj);
                _uow.Save();
                return Json(new { success = true, message = "حذف با موفقیت انجام شد" });
            }
            else
                return Json(new { success = false, message = "رویداد مورد نظر قابل حذف نمی باشد" });
        }
        #endregion

        #region Other Function
        private void setExhibitionCode(ExhibitionViewModel model)
        {
            var existCode = _exhibitionService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
                model.Code = _exhibitionService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
            else
                model.Code = 101;
        }

        private void loadDocuments(ExhibitionViewModel model, bool editMode)
        {
            if (editMode)
            {
                var defaultDocument = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.CoverImage).FirstOrDefault();
                if (defaultDocument != null)
                {
                    model.DefaultImage = new FileUploadViewModel(defaultDocument);
                    model.DefaultImage.Base64Content = _documentHelper.ReadBase64Content(model.Code, model.DefaultImage.EntityName, model.DefaultImage.FileName, "Cover");
                }
                else
                    model.DefaultImage = new FileUploadViewModel();
            }
            else
                model.DefaultImage = new FileUploadViewModel();
        }

        private static void loadExhibitionType(ExhibitionViewModel model)
        {
            model.ExhibitionTypeList = ListHelper.GetEnumItems<ExhibitionType>(withSelecteItems: true);
        }
        #endregion
    }
}
