using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Setting;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Helper.Documents
{
    public interface IDocumentHelper
    {
        public DocumentViewModel UploadFile(DocumentViewModel document, FileUploadViewModel fileItemsList, int folderCode, string entityName, DocumentType documentType);
        public void DeleteFile(string entityName, int folderCode, string fileName, string folderType);
        public void DeleteFolder(string entityName, int folderCode);
        public byte[] resizeImage(byte[] Content, int thumbWidth, int thumbHeight);
        public byte[] GetFile(int folderCode, string fileName, string entityName, string typeFolder);
        public string ReadBase64Content(int folderCode, string entityName, string fileName, string typeFolder);
    }
}
