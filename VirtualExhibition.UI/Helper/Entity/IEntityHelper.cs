using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.ViewModel.Blog;
using VirtualExhibition.UI.ViewModel.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Helper.Entity
{
    public interface IEntityHelper
    {
        public void UploadGalleryDocument(MultiFileUploadViewModel attachments, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.GalleryImage);
        public void UploadDefaultDocument(FileUploadViewModel defaultImage, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.CoverImage);
        public void UpdateGalleryDocument(MultiFileUploadViewModel attachments, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.GalleryImage);
        public void UpdateDefaultDocument(FileUploadViewModel defaultImage, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.CoverImage, string folderType = "Cover");
        public List<DocumentViewModel> GetDocumentList(string entityName, Guid relatedId, DocumentType documentType);
        public DocumentViewModel GetCoverImage(string entityName, Guid relatedId, DocumentType documentType);
        public void DeleteAllDocuments(Guid relatedId, int code, string entityName);
        Task<IEnumerable<ExhibitionListViewModel>> GetInProgressExhibitionList(DocumentType documentType);
        Task<IEnumerable<ExhibitionListViewModel>> GetPastExhibitionList(DocumentType documentType);
        Task<IEnumerable<ExhibitionListViewModel>> GetInFutureExhibitionList(DocumentType documentType);
        Task<IEnumerable<NewsListViewModel>> GetNewsList(DocumentType documentType);
        public IEnumerable<CompanyListViewModel> GetCompanyList(Guid exhibitionId, DocumentType documentType);
        public IEnumerable<CompanyListViewModel> GetPlanCompanyList(Guid planId, DocumentType documentType);
        public PlanViewModel GetPlan(Guid planId);
        public PaginateViewModel Pagination(int pageNumber, int itemCountPerPage, int itemCount);
        public string GetCookiesValue(HttpContext context, string cookieName);
    }
}
