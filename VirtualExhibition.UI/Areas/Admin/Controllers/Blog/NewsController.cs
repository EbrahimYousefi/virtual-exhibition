using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VirtualExhibition.Core.DomainModels.Blog;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Blog;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Blog;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.Attributes;
using VirtualExhibition.UI.Controllers;
using VirtualExhibition.UI.Helper.DateTimes;
using VirtualExhibition.UI.Helper.Documents;
using VirtualExhibition.UI.Helper.Entity;
using static VirtualExhibition.UI.Attributes.AuthorizationAttribute;

namespace VirtualExhibition.UI.Areas.Admin.Controllers.Blog
{
    [Authorization(Type = AuthorizationType.Admin)]
    [Area("Admin")]
    public class NewsController : BaseController
    {
        private INewsService _newsService;
        private IExhibitionService _exhibitionService;
        private IEntityHelper _entityHelper;
        private IDocumentHelper _documentHelper;
        private IDocumentService _documentService;
        private IUnitOfWork _uow;
        public NewsController(
            INewsService newsService,
            IExhibitionService exhibitionService,
            IUserService userService,
            IEntityHelper entityHelper,
            IDocumentHelper documentHelper,
            IDocumentService documentService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _newsService = newsService;
            _exhibitionService = exhibitionService;
            _entityHelper = entityHelper;
            _documentHelper = documentHelper;
            _documentService = documentService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var newsList = _newsService.GetAll().Include(a => a.Exhibition).AsQueryable();

            if (!string.IsNullOrEmpty(filterParameters))
            {
                newsList = newsFilter(filterParameters, newsList);
            }

            var pagesCount = await getPagesCount(newsList);
            newsList = newsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<NewsViewModelList>>(newsList);

            ConvertDate convertDate = new ConvertDate();
            result = result.Select(c => { c.PersianCreatedDate = convertDate.ConvertMiladiToShamsi(c.CreatedDate, "dd MMMM yyyy"); return c; }).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<NewsViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<News> newsFilter(string filterParameters, IQueryable<News> newsList)
        {
            newsList = newsList.Where(c => c.Title.ToLower().Contains(filterParameters.ToLower())
                                        || c.Description.ToLower().Contains(filterParameters.ToLower())
                                        || c.Exhibition.Title.ToLower().Contains(filterParameters.ToLower()));
            return newsList;
        }

        private async Task<int> getPagesCount(IQueryable<News> newsList)
        {
            var newsCount = await newsList.CountAsync();
            var pagesCount = newsCount / ElementsCountPerPage + (newsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new NewsViewModel();
            model.CreatorId = CurrentUser.UserId;
            setNewsCode(model);
            loadDocuments(model, false);
            loadClusterList(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(NewsViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.DefaultImage == null || model.DefaultImage.Base64Content == null)
                    return Json(new { success = false, message = " تصویر اصلی برای خبر مورد نظر الزامی است، لطفا درج شود" });

                var obj = Mapper.Map<News>(model);
                _entityHelper.UploadGalleryDocument(model.Attachments, model.Id, model.Code, "News");
                _entityHelper.UploadDefaultDocument(model.DefaultImage, model.Id, model.Code, "News");
                obj.CreatedDate = DateTime.Now;
                _newsService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = "خبر مورد نظر با موفقیت اضافه شد" });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _newsService.GetById(id);
            var model = Mapper.Map<NewsViewModel>(obj);
            model.IsEdit = true;
            loadDocuments(model, true);
            loadClusterList(model);
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(NewsViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.DefaultImage == null || model.DefaultImage.Base64Content == null)
                    return Json(new { success = false, message = " تصویر اصلی برای خبر مورد نظر الزامی است، لطفا درج شود" });

                var obj = _newsService.GetById(model.Id);
                Mapper.Map(model, obj);
                _entityHelper.UpdateGalleryDocument(model.Attachments, model.Id, model.Code, "News");
                _entityHelper.UpdateDefaultDocument(model.DefaultImage, model.Id, model.Code, "News");
                _uow.Save();
                return Json(new { success = true, message = "خبر مورد نظر با موفقیت ویرایش شد" });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _newsService.GetById(id);
            if (obj != null)
            {
                _entityHelper.DeleteAllDocuments(obj.Id, obj.Code, "News");
                _newsService.Delete(obj);
                _uow.Save();
                return Json(new { success = true, message = "حذف با موفقیت انجام شد" });
            }
            else
                return Json(new { success = false, message = "خبر مورد نظر قابل حذف نمی باشد" });
        }
        #endregion

        #region Other Function
        private void setNewsCode(NewsViewModel model)
        {
            var existCode = _newsService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
                model.Code = _newsService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
            else
                model.Code = 1001;
        }

        protected void loadDocuments(NewsViewModel model, bool editMode)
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

                var documentsList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.GalleryImage).AsEnumerable();
                if (documentsList.Any())
                {
                    model.Attachments = new MultiFileUploadViewModel(documentsList.AsEnumerable());
                    foreach (var item in model.Attachments.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.Attachments = new MultiFileUploadViewModel();
            }
            else
                model.Attachments = new MultiFileUploadViewModel();
        }

        private void loadClusterList(NewsViewModel model)
        {
            var exhibitionList = _exhibitionService.GetAll().Where(a => a.IsDeleted == false);
            model.ExhibitionList = exhibitionList.Select(c => new { c.Id, Title = c.Title }).ConvertForDropdown();
        }
        #endregion
    }
}
