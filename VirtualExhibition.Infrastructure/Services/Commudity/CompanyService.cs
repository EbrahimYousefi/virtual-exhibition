using Agrin2.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.Services.Commudity;

namespace VirtualExhibition.Infrastructure.Services.Commudity
{
    public class CompanyService : Repository<Company>, ICompanyService
    {
        public CompanyService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public Company GetByCode(int code)
        {
            var company = GetAll().FirstOrDefault(c => c.Code == code);
            return company;
        }

        public Company GetCompanyByUser(Guid userId)
        {
            var company = GetAll().FirstOrDefault(c => c.UserId == userId);
            return company;
        }
    }
}
