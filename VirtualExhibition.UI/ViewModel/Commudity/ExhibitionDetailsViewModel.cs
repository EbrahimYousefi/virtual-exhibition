using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class ExhibitionDetailsViewModel : BaseViewModel
    {
        public ExhibitionDetailsViewModel()
        {
            CoverImage = new DocumentViewModel();
        }

        public string Title { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ExhibitionType ExhibitionType { get; set; }
        public float Price { get; set; }
        public DocumentViewModel CoverImage { get; set; }
    }
}
