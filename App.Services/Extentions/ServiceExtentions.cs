using App.Repositories.UnitOfWorkItem;
using App.Repositories.Users;
using App.Services.UserServiceItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositories.Extentions
{
    public static class ServiceExtentions
    {
        public static IServiceCollection AddServiceExtentions(this IServiceCollection services,IConfiguration configuration)
        {


            services.AddScoped<IUserService, UserService>();

            return services;
        }
    }
}
