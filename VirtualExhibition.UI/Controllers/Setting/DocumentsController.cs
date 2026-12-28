using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Blog;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Helper.Documents;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Controllers.Setting
{
    public class DocumentsController : BaseController
    {
        private IUserService _userService;
        private IExhibitionService _exhibitionService;
        private INewsService _newsService;
        private ICompanyService _companyService;
        private IDocumentService _documentService;
        private readonly IDocumentHelper _documentHelper;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;

        public DocumentsController(
            IUserService userService,
            IExhibitionService exhibitionService,
            INewsService newsService,
            ICompanyService companyService,
            IDocumentService documentService,
            IDocumentHelper documentHelper,
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment)
        {
            _userService = userService;
            _exhibitionService = exhibitionService;
            _newsService = newsService;
            _companyService = companyService;
            _documentService = documentService;
            _documentHelper = documentHelper;
            _settings = settings;
            _environment = environment;
        }

        public IActionResult ShowImage(string fileName, string entityName, int folderCode, string typeFolder)
        {
            byte[] Content = _documentHelper.GetFile(folderCode, fileName, entityName, typeFolder);
            if (Content != null)
                return File(Content, "application/octet-stream");
            else return null;
        }

        [HttpPost]
        public ActionResult DownloadFile(int folderCode, string entityName, string fileName)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var downloadRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var filePath = $"{downloadRootFolder}\\{fileName}";
            var base64Content = _documentHelper.ReadBase64Content(folderCode, entityName, fileName, "Orginal");
            var content = Convert.FromBase64String(base64Content.Split(',')[1]);
            if (!Directory.Exists(downloadRootFolder))
                Directory.CreateDirectory(downloadRootFolder);
            System.IO.File.WriteAllBytes(filePath, content);
            return Json(new { fileName = fileName });
        }

        public ActionResult ShowFile(string fileName)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var downloadRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var filePath = $"{downloadRootFolder}\\{fileName}";
            if (System.IO.File.Exists(filePath))
            {
                byte[] content = System.IO.File.ReadAllBytes(filePath);
                System.IO.File.Delete(filePath);
                return File(content, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            else
                return null;
        }

        [HttpPost]
        public ActionResult DownloadFileInUploader(FileViewModel file)
        {
            var document = _documentService.GetById(file.Id);
            if (document != null)
            {
                int folderCode = getFolderCode(document);
                var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
                var downloadRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
                var filePath = $"{downloadRootFolder}\\{document.FileName}";
                var base64Content = _documentHelper.ReadBase64Content(folderCode, document.EntityName, document.FileName, "Orginal");
                var content = Convert.FromBase64String(base64Content.Split(',')[1]);
                if (!Directory.Exists(downloadRootFolder))
                    Directory.CreateDirectory(downloadRootFolder);
                System.IO.File.WriteAllBytes(filePath, content);
                return Json(new { fileName = document.FileName });
            }
            else
            {
                var base64 = file.Base64Content.Split(',')[1];
                base64 = RemoveInvalidChars(base64);

                var content = Convert.FromBase64String(base64);
                var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
                var downloadRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
                var filePath = $"{downloadRootFolder}\\{file.FileName}";
                if (!Directory.Exists(downloadRootFolder))
                    Directory.CreateDirectory(downloadRootFolder);
                System.IO.File.WriteAllBytes(filePath, content);
                return Json(new { fileName = file.FileName });
            }
        }

        private int getFolderCode(Document document)
        {
            int folderCode = 0;
            if (document.EntityName == "Exhibition")
                folderCode = _exhibitionService.GetById(document.RelatedId).Code;
            else if (document.EntityName == "News")
                folderCode = _newsService.GetById(document.RelatedId).Code;
            else if (document.EntityName == "Company")
                folderCode = _companyService.GetById(document.RelatedId).Code;
            else if (document.EntityName == "User")
                folderCode = _userService.GetById(document.RelatedId).Code;

            return folderCode;
        }

        public string RemoveInvalidChars(string strSource)
        {
            return Regex.Replace(strSource, @"[^0-9a-zA-Z=+\/]", "");
        }
    }
}
