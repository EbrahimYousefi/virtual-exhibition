using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class CompanyGalleryViewModel
    {
        public CompanyGalleryViewModel()
        {
            Documents = new List<DocumentViewModel>();
        }

        public int Code { get; set; }
        public List<DocumentViewModel> Documents { get; set; }
    }
}
