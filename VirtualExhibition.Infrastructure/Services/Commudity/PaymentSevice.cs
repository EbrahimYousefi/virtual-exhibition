using Agrin2.Data;
using System;
using System.Collections.Generic;
using System.Text;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.Services.Commudity;

namespace VirtualExhibition.Infrastructure.Services.Commudity
{
    public class PaymentSevice : Repository<Payment>, IPaymentSevice
    {
        public PaymentSevice(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
