using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Setting
{
    public class AgreementViewModel : BaseViewModel
    {
        public int Code { get; set; }
        public string Title { get; set; }
        public string Subject { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ExhibitionType ExhibitionType { get; set; }
        public float Price { get; set; }
    }
}
