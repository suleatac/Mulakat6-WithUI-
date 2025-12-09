using System;
using System.Collections.Generic;
using System.Text;

namespace App.Services.UserServiceItems
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAlUser();
    }
}
