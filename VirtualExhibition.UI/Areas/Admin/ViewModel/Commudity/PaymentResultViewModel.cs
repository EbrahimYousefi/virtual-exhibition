using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Commudity;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity
{
    public class PaymentResultViewModel
    {
        public string ExhibitionTitle { get; set; }
        public int ExhibitionCode { get; set; }
        public Guid ExhibitionId { get; set; }
        public float Price { get; set; }
        public long RefId { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public string Message { get; set; }
    }
}
