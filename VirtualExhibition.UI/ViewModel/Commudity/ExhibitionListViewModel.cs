using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class ExhibitionListViewModel : BaseViewModel
    {
        public string Title { get; set; }
        public string Subject { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime StartDate { get; set; }
        public ExhibitionType ExhibitionType { get; set; }
        public int Day { get; set; }
        public int Hour { get; set; }
        public int Minute { get; set; }
        public int Code { get; set; }
        public DocumentViewModel CoverImage { get; set; }
    }
}
