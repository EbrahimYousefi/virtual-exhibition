using Agrin2.Data;
using System;
using System.Collections.Generic;
using System.Text;
using VirtualExhibition.Core.DomainModels.Setting;

namespace VirtualExhibition.Core.Services.Setting
{
    public interface IUserService : IBaseService<User>
    {
        User GetUser(string userName);
        User GetUser(string userName, string password);
        User GetUser(Guid userId);
        public User GetUserByType(UserType userType);
    }
}
