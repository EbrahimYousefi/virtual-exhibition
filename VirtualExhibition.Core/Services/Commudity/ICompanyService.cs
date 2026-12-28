using Agrin2.Data;
using System;
using System.Collections.Generic;
using System.Text;
using VirtualExhibition.Core.DomainModels.Commudity;

namespace VirtualExhibition.Core.Services.Commudity
{
    public interface ICompanyService : IBaseService<Company>
    {
        Company GetCompanyByUser(Guid userId);
        Company GetByCode(int code);
    }
}
