using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace VirtualExhibition.Core.DomainModels.Commudity
{
    public class HallOption : BaseEntity
    {
        public int HallCode { get; set; }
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
    }
}
