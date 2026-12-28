using Agrin2.Data;
using System;
using System.Collections.Generic;
using System.Text;
using VirtualExhibition.Core.DomainModels.Blog;
using VirtualExhibition.Core.Services.Blog;

namespace VirtualExhibition.Infrastructure.Services.Blog
{
    public class NewsService : Repository<News>, INewsService
    {
        public NewsService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
