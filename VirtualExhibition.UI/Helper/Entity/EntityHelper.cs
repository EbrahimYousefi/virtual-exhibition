using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Blog;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.Helper.Documents;
using VirtualExhibition.UI.Helper.Security;
using VirtualExhibition.UI.ViewModel.Blog;
using VirtualExhibition.UI.ViewModel.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Helper.Entity
{
    public class EntityHelper : IEntityHelper
    {
        private IUserService _userService;
        private IExhibitionService _exhibitionService;
        private INewsService _newsService;
        private ICompanyService _companyService;
        private IDocumentHelper _documentHelper;
        private IDocumentService _documentService;
        private IPlanService _planService;

        public EntityHelper(
            IUserService userService,
            IExhibitionService exhibitionService,
            INewsService newsService,
            ICompanyService companyService,
            IDocumentHelper documentHelper,
            IDocumentService documentService,
            IPlanService planService)
        {
            _userService = userService;
            _exhibitionService = exhibitionService;
            _newsService = newsService;
            _companyService = companyService;
            _documentHelper = documentHelper;
            _documentService = documentService;
            _planService = planService;
        }

        #region Document
        public void UploadGalleryDocument(MultiFileUploadViewModel attachments, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.GalleryImage)
        {
            if (attachments != null && attachments.ItemsList != null)
            {
                foreach (var item in attachments.ItemsList)
                {
                    var document = new DocumentViewModel();
                    document.DocumentType = documentType;
                    document = _documentHelper.UploadFile(document, item, code, entityName, document.DocumentType);
                    setDocumentValue(document, relatedId, entityName);
                    addDocument(document);
                }
            }
        }

        public void UploadDefaultDocument(FileUploadViewModel defaultImage, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.CoverImage)
        {
            if (defaultImage != null && defaultImage.Base64Content != null)
            {
                var document = new DocumentViewModel();
                document.DocumentType = documentType;
                document = _documentHelper.UploadFile(document, defaultImage, code, entityName, document.DocumentType);
                setDocumentValue(document, relatedId, entityName);
                addDocument(document);
            }
        }

        public void UpdateGalleryDocument(MultiFileUploadViewModel attachments, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.GalleryImage)
        {
            var oldDocuments = _documentService.GetAll().Where(c => c.RelatedId == relatedId && c.DocumentType == documentType).AsEnumerable();
            if (attachments != null && attachments.ItemsList != null)
            {
                var existItems = attachments.ItemsList.Join(oldDocuments, c => c.Id, c => c.Id, (first, second) => second);
                var notExistItems = oldDocuments.Except(existItems);
                if (notExistItems.Count() > 0)
                {
                    foreach (var deletedItem in notExistItems)
                    {
                        var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == documentType).FirstOrDefault();
                        _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "Orginal");
                        _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "ThumbNail");
                        _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "Zoom");
                        deleteDocument(deletedItem);
                    }
                }
                var sharedList = attachments.ItemsList.Join(oldDocuments, c => c.Id, c => c.Id, (first, second) => first);
                var mustBeAddedList = attachments.ItemsList.Except(sharedList);
                if (mustBeAddedList.Count() > 0)
                {
                    foreach (var addedItem in mustBeAddedList)
                    {
                        var document = new DocumentViewModel();
                        document.DocumentType = documentType;
                        document = _documentHelper.UploadFile(document, addedItem, code, entityName, document.DocumentType);
                        setDocumentValue(document, relatedId, entityName);
                        addDocument(document);
                    }
                }
            }
            else
            {
                foreach (var deletedItem in oldDocuments)
                {
                    var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == documentType).FirstOrDefault();
                    _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "Orginal");
                    _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "ThumbNail");
                    _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "Zoom");
                    deleteDocument(deletedItem);
                }
            }
        }

        public void UpdateDefaultDocument(FileUploadViewModel defaultImage, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.CoverImage, string folderType = "Cover")
        {
            if (defaultImage.Base64Content != string.Empty)
            {
                var document = _documentService.GetById(defaultImage.Id);
                if (document == null)
                {
                    deleteDefaultDocument(relatedId, code, entityName, documentType, folderType);
                    UploadDefaultDocument(defaultImage, relatedId, code, entityName, documentType);
                }
            }
        }

        public void DeleteAllDocuments(Guid relatedId, int code, string entityName)
        {
            var documentList = _documentService.GetAll().Where(a => a.RelatedId == relatedId).AsEnumerable();
            if (documentList.Any())
            {
                _documentHelper.DeleteFolder(entityName, code);
                foreach (var documentItem in documentList)
                    deleteDocument(documentItem);
            }
        }

        public List<DocumentViewModel> GetDocumentList(string entityName, Guid relatedId, DocumentType documentType)
        {
            var model = new List<DocumentViewModel>();

            var documentList = _documentService.GetAll().Where(a => a.DocumentType == documentType && a.EntityName == entityName && a.RelatedId == relatedId).AsEnumerable();
            if (documentList.Any())
                model = Mapper.Map<List<DocumentViewModel>>(documentList);

            return model;
        }

        public DocumentViewModel GetCoverImage(string entityName, Guid relatedId, DocumentType documentType)
        {
            var model = new DocumentViewModel();

            var cover = _documentService.GetAll().Where(a => a.DocumentType == documentType && a.EntityName == entityName && a.RelatedId == relatedId).FirstOrDefault();
            if (cover != null)
                model = Mapper.Map<DocumentViewModel>(cover);

            return model;
        }

        private void setDocumentValue(DocumentViewModel document, Guid relatedId, string entityName)
        {
            document.EntityName = entityName;
            document.RelatedId = relatedId;
        }

        private void addDocument(DocumentViewModel document)
        {
            var obj = Mapper.Map<Document>(document);
            _documentService.Add(obj);
        }

        private void deleteDocument(Document deletedItem)
        {
            var document = _documentService.GetById(deletedItem.Id);
            if (document != null)
                _documentService.Delete(document);
        }

        private void deleteDefaultDocument(Guid relatedId, int code, string entityName, DocumentType documentType, string folderType)
        {
            var existDocumentInDB = _documentService.GetAll().Where(a => a.RelatedId == relatedId && a.DocumentType == documentType).FirstOrDefault();
            if (existDocumentInDB != null)
            {
                _documentHelper.DeleteFile(entityName, code, existDocumentInDB.FileName, folderType);
                _documentService.Delete(existDocumentInDB);
            }
        }

        private IQueryable<Document> getDocuments(DocumentType documentType)
        {
            var documentList = _documentService.GetAll().Where(a => a.DocumentType == documentType);
            return documentList;
        }
        #endregion

        #region Exhibition
        public async Task<IEnumerable<ExhibitionListViewModel>> GetInProgressExhibitionList(DocumentType documentType)
        {
            var documentList = getDocuments(documentType);
            var exhibitionList = await _exhibitionService.GetAll().Where(a => a.IsDeleted == false && a.EndDate >= DateTime.Now && a.StartDate < DateTime.Now).ToListAsync();

            var exhibitionDocumentList = exhibitionList.Join(documentList, a => a.Id, b => b.RelatedId, (first, second) => new
            {
                first.Id,
                first.Title,
                first.Code,
                first.Subject,
                first.EndDate,
                first.StartDate,
                first.ExhibitionType,
                Day = (first.EndDate - DateTime.Now).Days,
                Hour = (first.EndDate - DateTime.Now).Hours,
                Minute = (first.EndDate - DateTime.Now).Minutes,
                CoverImage = second
            }).AsQueryable();

            var model = Mapper.Map<IEnumerable<ExhibitionListViewModel>>(exhibitionDocumentList);
            return model;
        }

        public async Task<IEnumerable<ExhibitionListViewModel>> GetInFutureExhibitionList(DocumentType documentType)
        {
            var documentList = getDocuments(documentType);
            var exhibitionList = await _exhibitionService.GetAll().Where(a => a.IsDeleted == false && a.StartDate >= DateTime.Now).ToListAsync();

            var exhibitionDocumentList = exhibitionList.Join(documentList, a => a.Id, b => b.RelatedId, (first, second) => new
            {
                first.Id,
                first.Title,
                first.Code,
                first.Subject,
                first.EndDate,
                first.StartDate,
                first.ExhibitionType,
                Day = (first.StartDate - DateTime.Now).Days,
                Hour = (first.StartDate - DateTime.Now).Hours,
                Minute = (first.StartDate - DateTime.Now).Minutes,
                CoverImage = second
            }).AsQueryable();

            var model = Mapper.Map<IEnumerable<ExhibitionListViewModel>>(exhibitionDocumentList);
            return model;
        }

        public async Task<IEnumerable<ExhibitionListViewModel>> GetPastExhibitionList(DocumentType documentType)
        {
            var documentList = getDocuments(documentType);
            var exhibitionList = await _exhibitionService.GetAll().Where(a => a.IsDeleted == false && a.EndDate < DateTime.Now).ToListAsync();

            var exhibitionDocumentList = exhibitionList.Join(documentList, a => a.Id, b => b.RelatedId, (first, second) => new
            {
                first.Id,
                first.Title,
                first.Code,
                first.Subject,
                first.EndDate,
                first.StartDate,
                first.ExhibitionType,
                Day = (first.EndDate - DateTime.Now).Days,
                Hour = (first.EndDate - DateTime.Now).Hours,
                Minute = (first.EndDate - DateTime.Now).Minutes,
                CoverImage = second
            }).AsQueryable();

            var model = Mapper.Map<IEnumerable<ExhibitionListViewModel>>(exhibitionDocumentList);
            return model;
        }

        public PlanViewModel GetPlan(Guid planId)
        {
            var plan = _planService.GetById(planId);
            var model = Mapper.Map<PlanViewModel>(plan);

            return model;
        }
        #endregion

        #region News
        public async Task<IEnumerable<NewsListViewModel>> GetNewsList(DocumentType documentType)
        {
            var documentList = getDocuments(documentType);
            var newsList = await _newsService.GetAll().Include(a => a.User).Include(a => a.Exhibition).Where(a => a.Exhibition.IsDeleted == false).ToListAsync();

            var newsDocumentList = newsList.Join(documentList, a => a.Id, b => b.RelatedId, (first, second) => new
            {
                first.Id,
                first.Title,
                first.Code,
                first.Description,
                first.CreatedDate,
                ExhibitionTitle = first.Exhibition.Title,
                Creator = first.User.UserName,
                CoverImage = second
            }).AsQueryable();

            var model = Mapper.Map<IEnumerable<NewsListViewModel>>(newsDocumentList);
            return model;
        }
        #endregion

        #region Company
        public IEnumerable<CompanyListViewModel> GetCompanyList(Guid exhibitionId, DocumentType documentType)
        {
            var documentList = getDocuments(documentType);

            var companyList = _userService.GetAll().Include(a => a.Company).Include(a => a.Exhibition).Where(a => a.ExhibitionId == exhibitionId && a.Exhibition.IsDeleted == false && a.IsConfirmed == true && a.IsApproved == true && a.Company.PlanId != null && a.Company.PlanId != Guid.Empty);

            var companyDocumentList = companyList.Join(documentList, a => a.Company.Id, b => b.RelatedId, (first, second) => new
            {
                first.Id,
                first.CompanyName,
                Code = first.BoardName,
                first.CEOName,
                first.RegistrationNumber,
                first.ExhibitionId,
                ExhibitionTitle = first.Exhibition.Title,
                CompanyCode = first.Company.Code,
                CoverImage = second
            }).AsQueryable();

            var model = Mapper.Map<IEnumerable<CompanyListViewModel>>(companyDocumentList);
            return model;
        }

        public IEnumerable<CompanyListViewModel> GetPlanCompanyList(Guid planId, DocumentType documentType)
        {
            var documentList = getDocuments(documentType);

            var companyList = _userService.GetAll().Include(a => a.Company).Include(a => a.Exhibition).Where(a => a.Exhibition.IsDeleted == false && a.IsConfirmed == true && a.IsApproved == true && a.Company.PlanId != null && a.Company.PlanId != Guid.Empty && a.Company.PlanId == planId);

            var companyDocumentList = companyList.Join(documentList, a => a.Company.Id, b => b.RelatedId, (first, second) => new
            {
                first.Id,
                first.CompanyName,
                Code = first.BoardName,
                first.CEOName,
                first.RegistrationNumber,
                first.ExhibitionId,
                ExhibitionTitle = first.Exhibition.Title,
                CompanyCode = first.Company.Code,
                CoverImage = second
            }).AsQueryable();

            var model = Mapper.Map<IEnumerable<CompanyListViewModel>>(companyDocumentList);
            return model;
        }
        #endregion

        #region General
        public PaginateViewModel Pagination(int pageNumber, int itemCountPerPage, int itemCount)
        {
            var model = new PaginateViewModel();

            model.PageSize = itemCountPerPage;
            model.Count = itemCount;
            model.CurrentPage = pageNumber;
            model.TotalPages = (int)Math.Ceiling(decimal.Divide(model.Count, itemCountPerPage));
            model.ShowPrevious = model.CurrentPage > 1;
            model.ShowNext = model.CurrentPage < model.TotalPages;

            return model;
        }

        public string GetCookiesValue(HttpContext context, string cookieName)
        {
            string cookieValues = "";
            cookieName = CryptographyHelper.Encrypt(cookieName);
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
            {
                cookieValues = context.Request.Cookies[cookieName].ToString();
                cookieValues = CryptographyHelper.Decrypt(cookieValues);
            }

            return cookieValues;
        }
        #endregion
    }
}
