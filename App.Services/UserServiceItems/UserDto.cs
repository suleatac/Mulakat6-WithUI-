using System;
using System.Collections.Generic;
using System.Text;

namespace App.Services.UserServiceItems
{
    public record UserDto(int Id, string Name, string Surname, string Email, string Password, string Username);
}
