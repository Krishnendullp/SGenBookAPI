using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGen.DataAccess.Contexts;
using SGen.DataAccess.Interfaces;
using System;


namespace SGen.Web.Infrastructure.ServiceRegistration
{
    public static class DatabaseServiceRegistration
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<SGenDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // ISgenDbContext interface কে SGenDbContext এর সাথে bind করা
            services.AddScoped<ISgenDbContext>(provider => provider.GetRequiredService<SGenDbContext>());

            return services;
        }
    }
}
