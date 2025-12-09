using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositories.Users
{
    public class UserRepository(AppDbContext context):GenericRepository<User>(context),IUserRepository
    {
    }
}
