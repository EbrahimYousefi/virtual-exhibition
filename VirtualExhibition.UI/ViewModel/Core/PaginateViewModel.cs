using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.ViewModel.Core
{
    public class PaginateViewModel
    {
        public int CurrentPage { get; set; }
        public int Count { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public bool ShowPrevious { get; set; }
        public bool ShowNext { get; set; }
    }
}
