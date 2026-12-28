using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.Helper.Security;

namespace VirtualExhibition.UI.Attributes
{
    public class AuthorizationAttribute : ActionFilterAttribute
    {
        public AuthorizationType Type { get; set; }
        public string ReturnUri;

        public AuthorizationAttribute()
        {
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string uSCookie = CryptographyHelper.Encrypt("uS");
            string uTCookie = CryptographyHelper.Encrypt("uT");
            ReturnUri = filterContext.HttpContext.Request.Path.ToString();

            if (Type == AuthorizationType.Admin)
            {
                if (!(filterContext.HttpContext.Request.Cookies[uSCookie] != null && filterContext.HttpContext.Request.Cookies[uSCookie] == CryptographyHelper.Encrypt("virtualexhibition_userislogined") && filterContext.HttpContext.Request.Cookies[uTCookie] == CryptographyHelper.Encrypt("Admin")))
                    filterContext.Result = new RedirectResult("/Account/Login?returnUri=" + ReturnUri);
            }
            else if (Type == AuthorizationType.User)
            {
                if (!(filterContext.HttpContext.Request.Cookies[uSCookie] != null && filterContext.HttpContext.Request.Cookies[uSCookie] == CryptographyHelper.Encrypt("virtualexhibition_userislogined") && filterContext.HttpContext.Request.Cookies[uTCookie] == CryptographyHelper.Encrypt("User")))
                    filterContext.Result = new RedirectResult("/Account/Login?returnUri=" + ReturnUri);
            }
            else if (Type == AuthorizationType.All)
            {
                if (!(filterContext.HttpContext.Request.Cookies[uSCookie] != null && filterContext.HttpContext.Request.Cookies[uSCookie] == CryptographyHelper.Encrypt("virtualexhibition_userislogined")))
                    filterContext.Result = new RedirectResult("/Account/Login?returnUri=" + ReturnUri);
            }
            else
                filterContext.Result = new RedirectResult("/Account/Login?returnUri=" + ReturnUri);
        }

        public enum AuthorizationType
        {
            Admin,
            User,
            All
        }
    }
}
