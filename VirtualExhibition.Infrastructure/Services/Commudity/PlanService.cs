using Agrin2.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.Services.Commudity;

namespace VirtualExhibition.Infrastructure.Services.Commudity
{
    public class PlanService : Repository<Plan>, IPlanService
    {
        public PlanService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public Plan GetByCode(int planCode)
        {
            var plan = GetAll().FirstOrDefault(c => c.Code == planCode);
            return plan;
        }
    }
}
