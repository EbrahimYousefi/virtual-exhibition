using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using VirtualExhibition.Core.DomainModels.Setting;

namespace VirtualExhibition.Core.DomainModels.Commudity
{
    public class Company : BaseEntity
    {
        public string Description { get; set; }
        public int Code { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [ForeignKey("Plan")]
        public Guid? PlanId { get; set; }

        public User User { get; set; }
        public Plan Plan { get; set; }
    }
}
