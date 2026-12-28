using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class HallViewModel : BaseViewModel
    {
        public string Title { get; set; }
        public int Code { get; set; }

        public int PlanCode { get; set; }

        public float StartX { get; set; }
        public float StartY { get; set; }
        public float StartZ { get; set; }

        public float MaxX { get; set; }
        public float MinX { get; set; }
        public float MaxY { get; set; }
        public float MinY { get; set; }
        public float MaxZ { get; set; }
        public float MinZ { get; set; }

        public HallOptionViewModel HallOption { get; set; }
        public CompanyListViewModel HallPlanCompany { get; set; }
        public CompanyListViewModel ReverseHallPlanCompany { get; set; }
    }
}
