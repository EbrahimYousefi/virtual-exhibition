using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Authentication;

namespace VirtualExhibition.UI.Controllers
{
    public class BaseController : Controller
    {
        public int ElementsCountPerPage { get { return 10; } }
        public int ItemProductCountPerPage { get { return 6; } }
        public int ItemCompanyCountPerPage { get { return 6; } }

        static string key { get; set; } = "q3t6w9y$B&E)H@McQfTjWnZr4u7x!A%C*F-JaNdRgUkXp2s5v8y/B?E(G+KbPeSh";
        private IUserService _userService;
        protected LogginedStatus CurrentUser { get; set; }

        public BaseController()
        {
            CurrentUser = new LogginedStatus();
        }

        public BaseController(IUserService userService,
            IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            CurrentUser = new LogginedStatus(userService, httpContextAccessor);
        }

        public void SetCookie(string cookieName, string value, bool encryptValue = true, bool isRemember = true)
        {
            value = encryptValue ? Encrypt(value) : value;
            cookieName = encryptValue ? Encrypt(cookieName) : cookieName;
            var cookieOption = new CookieOptions
            {
                Expires = isRemember ? DateTime.Now.ToLocalTime().AddHours(24) : DateTime.Now.ToLocalTime().AddHours(1),
                Path = "/",
                HttpOnly = false,
                IsEssential = true,
            };
            Response.Cookies.Append(cookieName, value, cookieOption);
        }

        protected void AddExhibitionCookies(HttpContext context, string cookieName, string value, bool encryptValue = true)
        {
           var encryptCookieName = encryptValue ? Encrypt(cookieName) : cookieName;

            if (context.Request.Cookies[encryptCookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[encryptCookieName].ToString()))
            {
                string exhibitionValue = context.Request.Cookies[encryptCookieName].ToString();

                exhibitionValue = Decrypt(exhibitionValue);

                var newExhibitionValue = exhibitionValue + "|" + value;

                SetCookie(cookieName, newExhibitionValue);
            }
            else
                SetCookie(cookieName, value);
        }

        public string GetCookiesValue(HttpContext context, string cookieName)
        {
            string cookieValues = "";
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
                cookieValues = context.Request.Cookies[cookieName].ToString();

            return cookieValues;
        }

        protected void ExpirCookie(HttpContext context, string cookieName, bool encryptValue = true)
        {
            cookieName = encryptValue ? Encrypt(cookieName) : cookieName;
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
                Response.Cookies.Delete(cookieName);
        }

        protected static string Encrypt(string text)
        {
            using (var md5 = new MD5CryptoServiceProvider())
            {
                using (var tdes = new TripleDESCryptoServiceProvider())
                {
                    tdes.Key = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                    tdes.Mode = CipherMode.ECB;
                    tdes.Padding = PaddingMode.PKCS7;

                    using (var transform = tdes.CreateEncryptor())
                    {
                        byte[] textBytes = UTF8Encoding.UTF8.GetBytes(text);
                        byte[] bytes = transform.TransformFinalBlock(textBytes, 0, textBytes.Length);
                        return Convert.ToBase64String(bytes, 0, bytes.Length);
                    }
                }
            }
        }

        protected static string Decrypt(string cipher)
        {
            using (var md5 = new MD5CryptoServiceProvider())
            {
                using (var tdes = new TripleDESCryptoServiceProvider())
                {
                    tdes.Key = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                    tdes.Mode = CipherMode.ECB;
                    tdes.Padding = PaddingMode.PKCS7;

                    using (var transform = tdes.CreateDecryptor())
                    {
                        byte[] cipherBytes = Convert.FromBase64String(cipher);
                        byte[] bytes = transform.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                        return UTF8Encoding.UTF8.GetString(bytes);
                    }
                }
            }
        }
    }
}
