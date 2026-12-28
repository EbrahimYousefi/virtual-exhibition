using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity
{
    public class CompanyExhibitionDetailsViewModel : BaseViewModel
    {
        public string Title { get; set; }
        public string Subject { get; set; }
        public int Code { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ExhibitionType ExhibitionType { get; set; }
        public float Price { get; set; }
        public bool HasCompany { get; set; }
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; }
        public Guid PaymentId { get; set; }
        public bool HasPayment { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public DocumentViewModel CoverImage { get; set; }
    }
}
