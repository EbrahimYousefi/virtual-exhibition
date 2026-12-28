using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace VirtualExhibition.Core.DomainModels.Commudity
{
    public class JobOpportunityRequest : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public bool HasCv { get; set; }

        [ForeignKey("JobOpportunity")]
        public Guid JobOpportunityId { get; set; }

        public JobOpportunity JobOpportunity { get; set; }
    }
}
