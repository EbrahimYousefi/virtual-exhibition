using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity;
using VirtualExhibition.UI.Helper.Entity;
using VirtualExhibition.UI.ViewModel.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Controllers.Commudity
{
    public class ExhibitionController : BaseController
    {
        private IUserService _userService;
        private IExhibitionService _exhibitionService;
        private IHallService _hallService;
        private IHallOptionService _hallOptionService;
        private IPlanService _planService;
        private IPlanHallService _planHallService;
        private ICompanyService _companyService;
        private IDocumentService _documentService;
        private IEntityHelper _entityHelper;
        public ExhibitionController(
            IUserService userService,
            IExhibitionService exhibitionService,
            IHallService hallService,
            IHallOptionService hallOptionService,
            IPlanService planService,
            IPlanHallService planHallService,
            ICompanyService companyService,
            IDocumentService documentService,
            IEntityHelper entityHelper)
        {
            _userService = userService;
            _exhibitionService = exhibitionService;
            _hallService = hallService;
            _hallOptionService = hallOptionService;
            _planService = planService;
            _planHallService = planHallService;
            _companyService = companyService;
            _documentService = documentService;
            _entityHelper = entityHelper;
        }

        #region List
        public async Task<IActionResult> InProgressExhibition()
        {
            var model = await _entityHelper.GetInProgressExhibitionList(DocumentType.CoverImage);
            return View(model);
        }

        public async Task<IActionResult> InProgressExhibitionList()
        {
            var model = await _entityHelper.GetInProgressExhibitionList(DocumentType.CoverImage);
            return View(model);
        }

        public async Task<IActionResult> InFutureExhibitionList()
        {
            var model = await _entityHelper.GetInFutureExhibitionList(DocumentType.CoverImage);
            return View(model);
        }

        public async Task<IActionResult> PastExhibitionList()
        {
            var model = await _entityHelper.GetPastExhibitionList(DocumentType.CoverImage);
            return View(model);
        }

        public IActionResult List()
        {
            return View();
        }
        #endregion

        #region Details
        public async Task<IActionResult> Details(int exhibitionCode, string title)
        {
            var obj = await _exhibitionService.GetAll().Where(a => a.Code == exhibitionCode && a.IsDeleted == false).FirstOrDefaultAsync();
            if (obj != null)
            {
                var model = Mapper.Map<ExhibitionDetailsViewModel>(obj);

                model.CoverImage = _entityHelper.GetCoverImage("Exhibition", obj.Id, DocumentType.CoverImage);
                return View(model);
            }
            else
                return RedirectToAction("NotFoundPage", "Home");
        }

        public async Task<IActionResult> RelatedExhibition(int exhibitionCode)
        {
            var obj = await _exhibitionService.GetAll().Where(a => a.Code == exhibitionCode && a.IsDeleted == false).FirstOrDefaultAsync();
            if (obj != null)
            {
                var model = await _entityHelper.GetInProgressExhibitionList(DocumentType.CoverImage);
                model = model.Where(a => a.Code != obj.Code && (a.Subject.Contains(obj.Subject)
                                                                  || a.Title.Contains(obj.Title))
                                                                  || a.ExhibitionType == obj.ExhibitionType).Take(3);
                return View(model.Where(a => a.Code != obj.Code));
            }
            else
                return RedirectToAction("NotFoundPage", "Home");
        }

        public async Task<IActionResult> ExhibitionCompanyList(int exhibitionCode)
        {
            var obj = await _exhibitionService.GetAll().Where(a => a.Code == exhibitionCode && a.IsDeleted == false).FirstOrDefaultAsync();
            if (obj != null)
            {
                var model = _entityHelper.GetCompanyList(obj.Id, DocumentType.CompanyLogo);
                return View(model);
            }
            else
                return RedirectToAction("NotFoundPage", "Home");
        }

        public IActionResult ShowExhibitionDetail(Guid id)
        {
            var exhibitionDetail = _exhibitionService.GetById(id);
            if (exhibitionDetail != null)
            {
                return View(model: exhibitionDetail.Description);
            }

            return View();
        }
        #endregion

        #region Plan
        public IActionResult ShowPlan(int code, string title)
        {
            var company = _companyService.GetByCode(code);
            if (company != null)
            {
                if (company.PlanId == null || company.PlanId == Guid.Empty)
                    return RedirectToAction("List", "Exhibition");
                else
                {
                    var user = _userService.GetById(company.UserId);
                    var model = loadCompanyModel(company, user);
                    loadCompanyPlan(company, model);
                    loadNextCompany(model);
                    return View(model);
                }
            }
            else
                return RedirectToAction("NotFoundPage", "Home");
        }

        public IActionResult ShowPlanWithoutCompany(int planCode)
        {
            var plan = _planService.GetByCode(planCode);
            if (plan != null)
            {
                var model = Mapper.Map<PlanViewModel>(plan);
                loadPlanHall(model);
                return View(model);
            }
            else
                return RedirectToAction("NotFoundPage", "Home");
        }

        public async Task<IActionResult> LoadPlanCompany(Guid id)
        {
            var plan = _planService.GetById(id);
            if (plan != null)
            {
                var model = new List<CompanyListViewModel>();

                var inProgressExhibitionList = await _entityHelper.GetInProgressExhibitionList(DocumentType.CoverImage);

                if (inProgressExhibitionList.Any())
                {
                    var companyList = _entityHelper.GetPlanCompanyList(plan.Id, DocumentType.CompanyLogo);
                    if (companyList.Any())
                    {
                        var newCompanyList = companyList.Join(inProgressExhibitionList, a => a.ExhibitionId, b => b.Id, (first, second) => first);
                        if (newCompanyList.Any())
                            model = Mapper.Map<List<CompanyListViewModel>>(newCompanyList);
                    }
                }

                return View(model);
            }
            else
                return Json(new { success = false });
        }

        private void loadCompanyPlan(Company company, CompanyPlanViewModel model)
        {
            model.Plan = _entityHelper.GetPlan((Guid)company.PlanId);

            var hall = _planHallService.GetAll().Include(a => a.Hall).Where(a => a.PlanId == model.Plan.Id).FirstOrDefault();
            if (hall != null)
                model.HallCode = hall.Hall.Code;
            else
                model.HallCode = 1;
        }

        private CompanyPlanViewModel loadCompanyModel(Company company, User user)
        {
            var model = new CompanyPlanViewModel
            {
                BoardName = user.BoardName,
                CEOName = user.CEOName,
                RegistrationNumber = user.RegistrationNumber,
                CompanyName = user.CompanyName,
                Id = company.Id,
                CompanyCode = company.Code,
            };

            var exhibition = _exhibitionService.GetById((Guid)user.ExhibitionId);
            model.ExhibitionTitle = exhibition.Title;
            model.ExhibitionId = exhibition.Id;
            model.ExhibitionCode = exhibition.Code;

            model.CoverImage = _entityHelper.GetCoverImage("Company", model.Id, DocumentType.CompanyLogo);
            model.AudioFile = _entityHelper.GetCoverImage("Company", model.Id, DocumentType.Audio);

            return model;
        }

        public void loadNextCompany(CompanyPlanViewModel model)
        {
            var companyList = _entityHelper.GetCompanyList(model.ExhibitionId, DocumentType.CompanyLogo);
            companyList = companyList.Where(a => a.CompanyCode != model.CompanyCode);

            if (companyList.Any())
            {
                var cookieName = "Exhibition" + model.ExhibitionCode;
                var cookieValues = GetCookiesValue(HttpContext, Encrypt(cookieName));

                if (string.IsNullOrEmpty(cookieValues))
                {

                    var nextCompany = companyList.OrderBy(a => a.CompanyCode).FirstOrDefault();
                    model.NextCompanyCode = nextCompany.CompanyCode;
                    model.NextCompanyTitle = nextCompany.CompanyName;
                    model.HasNextCompany = true;

                    string newCookieValue = "Code_" + model.CompanyCode;

                    AddExhibitionCookies(HttpContext, cookieName, newCookieValue);
                }
                else
                {
                    var viewCompanyCodeList = new List<int>();

                    cookieValues = Decrypt(cookieValues);
                    string[] exhibitionValueSplited = cookieValues.Split('|');

                    foreach (var item in exhibitionValueSplited)
                    {
                        string[] singleValue = item.Split('_');
                        int companyCode = int.Parse(singleValue[1]);
                        if (companyCode > 0)
                            viewCompanyCodeList.Add(companyCode);
                    }

                    var viewCompanyList = companyList.Join(viewCompanyCodeList, a => a.CompanyCode, b => b, (first, second) => first);
                    var newCompanyList = companyList.Except(viewCompanyList);

                    if (newCompanyList.Any())
                    {
                        var nextCompany = newCompanyList.OrderBy(a => a.CompanyCode).FirstOrDefault();
                        model.NextCompanyCode = nextCompany.CompanyCode;
                        model.NextCompanyTitle = nextCompany.CompanyName;
                        model.HasNextCompany = true;

                        string newCookieValue = "Code_" + model.CompanyCode;

                        AddExhibitionCookies(HttpContext, cookieName, newCookieValue);
                    }
                    else
                    {
                        ExpirCookie(HttpContext, cookieName);

                        var nextCompany = companyList.OrderBy(a => a.CompanyCode).FirstOrDefault();
                        model.NextCompanyCode = nextCompany.CompanyCode;
                        model.NextCompanyTitle = nextCompany.CompanyName;
                        model.HasNextCompany = true;
                    }
                }
            }
        }

        public IActionResult ShowCompanyDetail(Guid id)
        {
            var company = _companyService.GetById(id);
            if (company != null)
            {
                var user = _userService.GetById(company.UserId);
                var model = Mapper.Map<CompanyDetailViewModel>(user);

                model.Description = company.Description;

                return View(model);
            }
            else
                return Json(new { success = false });
        }

        public IActionResult ShowCompanyGallery(Guid id)
        {
            var company = _companyService.GetById(id);
            if (company != null)
            {
                var model = new CompanyGalleryViewModel();
                model.Code = company.Code;

                var galleryList = _documentService.GetAll().Where(c => c.RelatedId == company.Id && c.DocumentType == DocumentType.GalleryImage);
                if (galleryList.Any())
                    model.Documents = Mapper.Map<List<DocumentViewModel>>(galleryList);

                return View(model);
            }
            else
                return Json(new { success = false });
        }

        public IActionResult ShowCompanyFile(Guid id)
        {
            var company = _companyService.GetById(id);
            if (company != null)
            {
                var model = new CompanyGalleryViewModel();
                model.Code = company.Code;

                var galleryList = _documentService.GetAll().Where(c => c.RelatedId == company.Id && c.DocumentType == DocumentType.File);
                if (galleryList.Any())
                    model.Documents = Mapper.Map<List<DocumentViewModel>>(galleryList);

                return View(model);
            }
            else
                return Json(new { success = false });
        }
        #endregion

        #region Hall
        public IActionResult ShowHall(int hallCode)
        {
            if (hallCode != 0)
            {
                var currentHall = _hallService.GetByCode(hallCode);

                if (currentHall == null)
                    return RedirectToAction("NotFoundPage", "Home");

                var model = Mapper.Map<HallViewModel>(currentHall);
                loadHallPlan(model);
                loadHallOption(model);

                return View(model);
            }
            else
            {
                var currentHall = _hallService.GetByCode(1);

                if (currentHall == null)
                    return RedirectToAction("NotFoundPage", "Home");

                var model = Mapper.Map<HallViewModel>(currentHall);

                loadHallPlan(model);
                loadHallOption(model);

                return View(model);
            }
        }

        public IActionResult ShowHallGuid(int hallCode)
        {
            var model = new HallOptionViewModel();

            var hallOption = _hallOptionService.GetHallByCode(hallCode);
            if (hallOption != null)
            {
                model = Mapper.Map<HallOptionViewModel>(hallOption);
                model.CurrentHallCode = hallCode;
                hallSideCompanyName(model);
            }

            return View(model);
        }

        public IActionResult ShowAllHallGuid(int hallCode)
        {
            var model = new AllHallGuidViewModel();

            model.CurrentHallCode = hallCode;

            var hallList = _hallService.GetAll();
            if (hallList.Any())
            {
                foreach (var hallItem in hallList)
                {
                    var hall = Mapper.Map<HallViewModel>(hallItem);
                    loadHallPlan(hall);
                    model.Halls.Add(hall);
                }
            }

            return View(model);
        }

        private void loadHallPlan(HallViewModel model)
        {
            var planHall = _planHallService.GetAll().Where(a => a.HallId == model.Id).FirstOrDefault();
            var plan = _planService.GetById(planHall.PlanId);

            model.PlanCode = plan.Code;

            loadHallPlanFirstCompany(model, plan, false);
        }

        private void loadHallOption(HallViewModel model)
        {
            var hallOption = _hallOptionService.GetHallByCode(model.Code);
            if (hallOption != null)
            {
                model.HallOption = Mapper.Map<HallOptionViewModel>(hallOption);

                if (model.HallOption.HasReversePlan)
                {
                    var plan = _planService.GetByCode(model.HallOption.ReversePlanCode);
                    loadHallPlanFirstCompany(model, plan, true);
                }
            }
        }

        private void loadHallPlanFirstCompany(HallViewModel model, Plan plan, bool isReverse)
        {
            var inProgressExhibitionList = _entityHelper.GetInProgressExhibitionList(DocumentType.CoverImage).Result;

            if (inProgressExhibitionList.Any())
            {
                var companyList = _entityHelper.GetPlanCompanyList(plan.Id, DocumentType.CompanyLogo);
                if (companyList.Any())
                {
                    var newCompanyList = companyList.Join(inProgressExhibitionList, a => a.ExhibitionId, b => b.Id, (first, second) => first);
                    if (newCompanyList.Any())
                    {
                        var firstHallPlanCompany = newCompanyList.OrderBy(a => Guid.NewGuid()).FirstOrDefault();
                        if (firstHallPlanCompany != null)
                        {
                            if (isReverse)
                            {
                                model.ReverseHallPlanCompany = Mapper.Map<CompanyListViewModel>(firstHallPlanCompany);
                            }
                            else
                            {
                                model.HallPlanCompany = Mapper.Map<CompanyListViewModel>(firstHallPlanCompany);
                            }
                        }
                    }
                }
            }
        }

        private void loadPlanHall(PlanViewModel model)
        {
            var planHall = _planHallService.GetAll().Where(a => a.PlanId == model.Id).FirstOrDefault();
            var hall = _hallService.GetById(planHall.HallId);

            model.HallCode = hall.Code;
        }

        private void hallSideCompanyName(HallOptionViewModel model)
        {
            if (model.HasUpHall)
            {
                var plan = _planService.GetByCode(model.UpHallCode);
                getHallSideCompanyName(model, plan, "up");
            }

            if (model.HasDownHall)
            {
                var plan = _planService.GetByCode(model.DownHallCode);
                getHallSideCompanyName(model, plan, "down");
            }

            if (model.HasRightHall)
            {
                var plan = _planService.GetByCode(model.RightHallCode);
                getHallSideCompanyName(model, plan, "right");
            }

            if (model.HasLeftHall)
            {
                var plan = _planService.GetByCode(model.LeftHallCode);
                getHallSideCompanyName(model, plan, "left");
            }

            if (model.CurrentHallCode != 0)
            {
                var plan = _planService.GetByCode(model.CurrentHallCode);
                getHallSideCompanyName(model, plan, "current");
            }

        }

        private void getHallSideCompanyName(HallOptionViewModel model, Plan plan, string side)
        {
            var inProgressExhibitionList = _entityHelper.GetInProgressExhibitionList(DocumentType.CoverImage).Result;

            if (inProgressExhibitionList.Any())
            {
                var companyList = _entityHelper.GetPlanCompanyList(plan.Id, DocumentType.CompanyLogo);
                if (companyList.Any())
                {
                    var newCompanyList = companyList.Join(inProgressExhibitionList, a => a.ExhibitionId, b => b.Id, (first, second) => first);
                    if (newCompanyList.Any())
                    {
                        var firstHallPlanCompany = newCompanyList.OrderBy(a => Guid.NewGuid()).FirstOrDefault();
                        if (firstHallPlanCompany != null)
                        {
                            if (side == "up")
                            {
                                model.UpHallCompanyName = firstHallPlanCompany.CompanyName;
                            }
                            else if(side == "down")
                            {
                                model.DownHallCompanyName = firstHallPlanCompany.CompanyName;
                            }
                            else if (side == "right")
                            {
                                model.RightHallCompanyName = firstHallPlanCompany.CompanyName;
                            }
                            else if (side == "left")
                            {
                                model.LeftHallCompanyName = firstHallPlanCompany.CompanyName;
                            }
                            else if (side == "current")
                            {
                                model.CurrentHallCompanyName = firstHallPlanCompany.CompanyName;
                            }
                        }
                    }
                }
            }
        }
        #endregion
    }
}