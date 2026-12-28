using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Blog
{
    public class NewsByPaginationViewModel
    {
        public NewsByPaginationViewModel()
        {
            Paginate = new PaginateViewModel();
        }

        public IEnumerable<NewsListViewModel> NewsList { get; set; }
        public PaginateViewModel Paginate { get; set; }
    }
}
