using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Helper.Documents
{
    public class DocumentHelper : IDocumentHelper
    {
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;
        public DocumentHelper(
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment)
        {
            _settings = settings;
            _environment = environment;
        }

        public DocumentViewModel UploadFile(DocumentViewModel document, FileUploadViewModel fileItemsList, int folderCode, string entityName, DocumentType documentType)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var folderPath = $"{uploadsRootFolder}\\{entityName}\\{folderCode}";
            document.RelativePath = folderPath;
            document.FileName = fileItemsList.FileName;

            if (documentType == DocumentType.GalleryImage)
            {
                upload(folderPath, "Orginal", Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), fileItemsList);
                var thumbNail = resizeImage(Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), 108, 72);
                upload(folderPath, "ThumbNail", thumbNail, fileItemsList);
                upload(folderPath, "Zoom", Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), fileItemsList);
            }

            else if (documentType == DocumentType.CoverImage)
            {
                var cover = resizeImage(Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), 500, 300);
                upload(folderPath, "Cover", cover, fileItemsList);
            }

            else if (documentType == DocumentType.ProfileImage || documentType == DocumentType.CompanyLogo)
                upload(folderPath, "Orginal", Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), fileItemsList);

            else if (documentType == DocumentType.File)
                upload(folderPath, "Orginal", Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), fileItemsList);

            else if (documentType == DocumentType.Audio)
                upload(folderPath, "Audio", Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), fileItemsList);

            return document;
        }

        public void DeleteFile(string entityName, int folderCode, string fileName, string folderType)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var documentPath = $"{uploadsRootFolder}\\{entityName}\\{folderCode}\\{folderType}\\{fileName}";
            if (File.Exists(documentPath))
                File.Delete(documentPath);
        }

        public void DeleteFolder(string entityName, int folderCode)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var folderPath = $"{uploadsRootFolder}\\{entityName}\\{folderCode}";
            if (Directory.Exists(folderPath))
                Directory.Delete(folderPath, true);
        }

        private static void upload(string folderPath, string fileFolderType, byte[] fileContent, FileUploadViewModel file)
        {
            var documentPath = $"{folderPath}\\{fileFolderType}";
            if (!Directory.Exists(documentPath))
                Directory.CreateDirectory(documentPath);
            FileStream fileStream = File.Create($"{documentPath}\\{file.FileName }");
            fileStream.Write(fileContent, 0, fileContent.Length);
            fileStream.Close();
        }

        public byte[] resizeImage(byte[] content, int thumbWidth, int thumbHeight)
        {
            using (MemoryStream ms = new MemoryStream())
            using (Image thumbnail = Image.FromStream(new MemoryStream(content)).GetThumbnailImage(thumbWidth, thumbHeight, null, new IntPtr()))
            {
                thumbnail.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public byte[] GetFile(int folderCode, string fileName, string entityName, string typeFolder)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var documentPath = $"{uploadsRootFolder}\\{entityName}\\{folderCode}\\{typeFolder}\\{fileName}";
            if (File.Exists(documentPath))
            {
                var content = File.ReadAllBytes(documentPath);
                return content;
            }
            else return null;
        }

        public string ReadBase64Content(int folderCode, string entityName, string fileName, string typeFolder)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var documentPath = $"{uploadsRootFolder}/{entityName}/{folderCode}/{typeFolder}/{fileName}";
            if (File.Exists(documentPath))
            {
                var content = File.ReadAllBytes(documentPath);
                if (content != null)
                {
                    var result = "data:image/" + Path.GetExtension(fileName).Replace(".", "") + ";base64," + Convert.ToBase64String(content);
                    return result;
                }
            }
            return string.Empty;
        }
    }
}
