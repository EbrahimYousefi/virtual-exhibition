using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using VirtualExhibition.Core.DomainModels.Setting;

namespace VirtualExhibition.Core.DomainModels.Commudity
{
    public class Plan : BaseEntity
    {
        public string Title { get; set; }
        public int Code { get; set; }

        public float StartX { get; set; }
        public float StartY { get; set; }
        public float StartZ { get; set; }

        public float MaxX { get; set; }
        public float MinX { get; set; }
        public float MaxY { get; set; }
        public float MinY { get; set; }
        public float MaxZ { get; set; }
        public float MinZ { get; set; }

        public virtual ICollection<Company> Companies { get; set; }
        public virtual ICollection<PlanHall> PlanHalls { get; set; }

    }
}
