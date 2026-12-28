using Agrin2.Data;
using System;
using System.Collections.Generic;
using System.Text;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.Services.Commudity;

namespace VirtualExhibition.Infrastructure.Services.Commudity
{
    public class JobOpportunityRequestService : Repository<JobOpportunityRequest>, IJobOpportunityRequestService
    {
        public JobOpportunityRequestService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
