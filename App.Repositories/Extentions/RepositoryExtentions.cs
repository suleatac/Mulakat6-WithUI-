using App.Repositories.UnitOfWorkItem;
using App.Repositories.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositories.Extentions
{
    public static class RepositoryExtentions
    {
        public static IServiceCollection AddRepositoryExtentions(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(
                (serviceProvider, options) => {

                    var connectionToString = configuration.GetSection(ConnectionToStringOption.Key).Get<ConnectionToStringOption>();

                    options.UseSqlServer(connectionToString!.SqlServer, assemlyAction => {
                        assemlyAction.MigrationsAssembly(typeof(RepositoryAssembly).Assembly.FullName);
                    });
                
                });


            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
