using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class HallOptionViewModel
    {
        public int CurrentHallCode { get; set; }
        public bool HasUpHall { get; set; }
        public bool HasDownHall { get; set; }
        public bool HasRightHall { get; set; }
        public bool HasLeftHall { get; set; }
        public int UpHallCode { get; set; }
        public int DownHallCode { get; set; }
        public int LeftHallCode { get; set; }
        public int RightHallCode { get; set; }
        public bool HasReversePlan { get; set; }
        public int ReversePlanCode { get; set; }
        public string CurrentHallCompanyName { get; set; }
        public string UpHallCompanyName { get; set; }
        public string DownHallCompanyName { get; set; }
        public string RightHallCompanyName { get; set; }
        public string LeftHallCompanyName { get; set; }

    }
}
