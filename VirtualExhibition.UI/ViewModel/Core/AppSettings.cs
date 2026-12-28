using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.ViewModel.Core
{
    public class AppSettings
    {
        public DocumentSetting Document { get; set; }
        public GoogleReCaptchaKey GoogleReCaptchaKey { get; set; }
        public EmailInformation EmailInformation { get; set; }
        public CookieSetting CookieSetting { get; set; }
    }

    public class DocumentSetting
    {
        public string PhysicalRootPath { get; set; }
        public int MaxDocumentLength { get; set; }
        public int MinDocumentLength { get; set; }
    }

    public class GoogleReCaptchaKey
    {
        public string ClientKey { get; set; }
        public string SecretKey { get; set; }
    }

    public class EmailInformation
    {
        public string EmailAddress { get; set; }
        public string EmailPassword { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
    }

    public class CookieSetting
    {
        public string SameSiteModeOption { get; set; }
        public string Domain { get; set; }
    }
}
