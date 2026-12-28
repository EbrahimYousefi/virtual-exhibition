using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Blog
{
    public class NewsDetailsViewModel : BaseViewModel
    {
        public NewsDetailsViewModel()
        {
            Documents = new List<DocumentViewModel>();
        }

        public string Title { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ExhibitionTitle { get; set; }
        public string ExhibitionCode { get; set; }
        public string UserUserName { get; set; }
        public DocumentViewModel CoverImage { get; set; }
        public List<DocumentViewModel> Documents { get; set; }
    }
}
