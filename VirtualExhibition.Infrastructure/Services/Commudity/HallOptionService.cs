using Agrin2.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.Services.Commudity;

namespace VirtualExhibition.Infrastructure.Services.Commudity
{
    public class HallOptionService : Repository<HallOption>, IHallOptionService
    {
        public HallOptionService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public HallOption GetHallByCode(int code)
        {
            var hallOption = GetAll().FirstOrDefault(c => c.HallCode == code);
            return hallOption;
        }
    }
}
