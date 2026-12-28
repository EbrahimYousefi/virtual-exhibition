using Agrin2.Data;
using System;
using System.Collections.Generic;
using System.Text;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.Core.Services.Setting;

namespace VirtualExhibition.Infrastructure.Services.Setting
{
    public class DocumentService : Repository<Document>, IDocumentService
    {
        public DocumentService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
