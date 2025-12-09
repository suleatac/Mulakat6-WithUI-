using App.Repositories.UnitOfWorkItem;
using App.Repositories.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Services.UserServiceItems
{
    public class UserService(IUserRepository userRepo, IUnitOfWork unitOfWork) : IUserService
    {
        public async Task<List<UserDto>> GetAlUser()
        {
            var users = await userRepo.getAll().ToListAsync();
            var Gidecek = users.Select(x => new UserDto(x.Id, x.Name, x.Surname, x.Email, x.Password, x.Username)).ToList();
            return Gidecek;
        }
    }
}
