using Microsoft.Extensions.DependencyInjection;
using SGen.DataAccess.Interfaces;
using SGen.DataAccess.Repositories;
using SGen.DomainServices.Common;
using SGen.DomainServices.Interfaces;
using SGen.DomainServices.Services;
using System;


namespace SGen.Web.Infrastructure.ServiceRegistration
{
    public static class DomainServiceRegistration
    {
        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IProjectMasterService, ProjectMasterService>();
            services.AddScoped<IItemMasterService, ItemMasterService>();
            services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
            services.AddScoped<ISupplierMasterService, SupplierMasterService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IdentityServices>();
            services.AddScoped<IUnitService, UnitService>();
            return services;
        }
    }
}
