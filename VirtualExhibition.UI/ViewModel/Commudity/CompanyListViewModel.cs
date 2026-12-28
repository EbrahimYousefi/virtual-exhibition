using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class CompanyListViewModel : BaseViewModel
    {
        public string CompanyName { get; set; }
        public string RegistrationNumber { get; set; }
        public string BoardName { get; set; }
        public string CEOName { get; set; }
        public int CompanyCode { get; set; }
        public Guid ExhibitionId { get; set; }
        public string ExhibitionTitle { get; set; }
        public DocumentViewModel CoverImage { get; set; }
    }
}
