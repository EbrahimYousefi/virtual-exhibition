using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Blog
{
    public class NewsListViewModel : BaseViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public string ExhibitionTitle { get; set; }
        public string Creator { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Date { get; set; }
        public DocumentViewModel CoverImage { get; set; }
    }
}
