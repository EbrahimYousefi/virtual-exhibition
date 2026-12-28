using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Blog;
using VirtualExhibition.UI.Helper.Entity;
using VirtualExhibition.UI.ViewModel.Blog;

namespace VirtualExhibition.UI.Controllers.Blog
{
    public class NewsController : BaseController
    {
        private INewsService _newsService;
        private IEntityHelper _entityHelper;
        public NewsController(
            INewsService newsService,
            IEntityHelper entityHelper)
        {
            _newsService = newsService;
            _entityHelper = entityHelper;
        }

        #region List
        public async Task<IActionResult> HomePageNewsList()
        {
            var model = await _entityHelper.GetNewsList(DocumentType.CoverImage);
            return View(model.Take(6));
        }

        public async Task<IActionResult> List(int page = 1)
        {
            var model = await _entityHelper.GetNewsList(DocumentType.CoverImage);

            var result = new NewsByPaginationViewModel
            {
                NewsList = model,
                Paginate = _entityHelper.Pagination(page, ItemProductCountPerPage, model.Count())
            };

            result.NewsList = result.NewsList.Skip((result.Paginate.CurrentPage - 1) * ItemProductCountPerPage).Take(ItemProductCountPerPage).ToList();

            return View(result);
        }
        #endregion

        #region Details
        public async Task<IActionResult> Details(int newsCode, string title)
        {
            var obj = await _newsService.GetAll().Include(a => a.Exhibition).Include(a => a.User).Where(a => a.Code == newsCode).FirstOrDefaultAsync();
            if (obj != null)
            {
                var model = Mapper.Map<NewsDetailsViewModel>(obj);

                model.Documents = _entityHelper.GetDocumentList("News", obj.Id, DocumentType.GalleryImage);
                model.CoverImage = _entityHelper.GetCoverImage("News", obj.Id, DocumentType.CoverImage);
                return View(model);
            }
            else
                return RedirectToAction("NotFoundPage", "Home");
        }

        public async Task<IActionResult> RelatedNews(int newsCode)
        {
            var obj = await _newsService.GetAll().Include(a => a.Exhibition).Include(a => a.User).Where(a => a.Code == newsCode).FirstOrDefaultAsync();
            if (obj != null)
            {
                var model = await _entityHelper.GetNewsList(DocumentType.CoverImage);
                model = model.Where(a => a.Code != newsCode && (a.Title.Contains(obj.Title) 
                                                            || a.ExhibitionTitle.Contains(obj.Exhibition.Title) 
                                                            || a.Description.Contains(obj.Description) 
                                                            || a.Creator.Contains(obj.User.UserName))).OrderByDescending(a => a.CreatedDate).Take(10);
                return View(model);
            }
            else
                return RedirectToAction("NotFoundPage", "Home");
        }
        #endregion
    }
}
