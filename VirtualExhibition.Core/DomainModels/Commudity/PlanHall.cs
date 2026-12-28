using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace VirtualExhibition.Core.DomainModels.Commudity
{
    public class PlanHall : BaseEntity
    {
        public Guid PlanId { get; set; }
        public Guid HallId { get; set; }

        public Plan Plan { get; set; }
        public Hall Hall { get; set; }
    }
}
