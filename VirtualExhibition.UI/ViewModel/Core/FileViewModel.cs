using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.ViewModel.Core
{
    public class FileViewModel : BaseViewModel
    {
        public string FileName { get; set; }
        public string Base64Content { get; set; }
    }
}
