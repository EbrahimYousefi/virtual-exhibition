using Agrin2.Data;
using System;
using System.Collections.Generic;
using System.Text;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.Services.Commudity;

namespace VirtualExhibition.Infrastructure.Services.Commudity
{
    public class JobOpportunityService : Repository<JobOpportunity>, IJobOpportunityService
    {
        public JobOpportunityService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
