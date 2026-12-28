using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.DomainModels.Setting;

namespace VirtualExhibition.Core.DomainModels.Blog
{
    public class News : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }

        [ForeignKey("User")]
        public Guid CreatorId { get; set; }

        [ForeignKey("Exhibition")]
        public Guid? ExhibitionId { get; set; }

        public User User { get; set; }
        public Exhibition Exhibition { get; set; }
    }
}
