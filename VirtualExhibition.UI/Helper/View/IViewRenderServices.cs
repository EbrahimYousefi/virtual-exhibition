using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.Helper.View
{
    public interface IViewRenderServices
    {
        string RenderToStringAsync(string viewName, object model);
    }
}
