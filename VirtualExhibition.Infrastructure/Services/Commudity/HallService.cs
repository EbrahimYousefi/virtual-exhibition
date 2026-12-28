using Agrin2.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.Services.Commudity;

namespace VirtualExhibition.Infrastructure.Services.Commudity
{
    public class HallService :  Repository<Hall>, IHallService
    {
        public HallService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public Hall GetByCode(int code)
        {
            var hall = GetAll().FirstOrDefault(c => c.Code == code);
            return hall;
        }
    }
}
