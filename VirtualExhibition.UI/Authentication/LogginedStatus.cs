using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Helper.Security;

namespace VirtualExhibition.UI.Authentication
{
    public class LogginedStatus
    {
        public Guid UserId { get; set; }
        private IUserService _userService;
        private IHttpContextAccessor _httpContextAccessor;

        public LogginedStatus()
        {
        }

        public LogginedStatus(
            IUserService userService,
            IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;
            GetCurrentUser();
        }

        private void GetCurrentUser()
        {
            string cookieName = CryptographyHelper.Encrypt("uL");
            if (_httpContextAccessor.HttpContext.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(_httpContextAccessor.HttpContext.Request.Cookies[cookieName].ToString()))
            {
                string userName = _httpContextAccessor.HttpContext.Request.Cookies[cookieName];
                userName = CryptographyHelper.Decrypt(userName);
                var user = _userService.GetUser(userName);
                if (user != null)
                    UserId = user.Id;
            }
        }
    }
}
