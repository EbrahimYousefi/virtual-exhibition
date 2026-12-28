using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class JobOpportunityListViewModel : BaseViewModel
    {
        public string Title { get; set; }
        public string Field { get; set; }
        public string Description { get; set; }
        public int Number { get; set; }
        public Gender Gender { get; set; }
        public Degree Degree { get; set; }
        public DateTime? Deadline { get; set; }
        public string PersianDeadline { get; set; }
        public DateTime CreatedDate { get; set; }

        public Guid UserId { get; set; }
    }
}
