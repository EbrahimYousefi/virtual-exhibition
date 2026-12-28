using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class CompanyPlanViewModel : BaseViewModel
    {
        public PlanViewModel Plan { get; set; }
        public DocumentViewModel CoverImage { get; set; }
        public DocumentViewModel AudioFile { get; set; }
        public string CompanyName { get; set; }
        public string RegistrationNumber { get; set; }
        public string BoardName { get; set; }
        public string CEOName { get; set; }
        public int CompanyCode { get; set; }
        public int HallCode { get; set; }
        public int NextCompanyCode { get; set; }
        public string NextCompanyTitle { get; set; }
        public string ExhibitionTitle { get; set; }
        public int ExhibitionCode { get; set; }
        public Guid ExhibitionId { get; set; }
        public bool HasNextCompany { get; set; }
    }
}
