using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class AllHallGuidViewModel
    {
        public AllHallGuidViewModel()
        {
            Halls = new List<HallViewModel>();
        }

        public int CurrentHallCode { get; set; }
        public List<HallViewModel> Halls { get; set; }
    }
}
