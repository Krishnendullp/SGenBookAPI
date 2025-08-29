using Microsoft.Extensions.DependencyInjection;
using SGen.DataAccess.Helpers;
using SGen.DataAccess.Interfaces;
using SGen.DataAccess.Repositories;


namespace SGen.Web.Infrastructure.ServiceRegistration
{
    public static class RepositoryServiceRegistration
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IProjectMasterRepository, ProjectMasterRepository>();
            services.AddScoped<IItemMasterRepository, ItemMasterRepository>();
            services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IPrimaryKeyGenerator, PrimaryKeyGenerator>();
            services.AddScoped<ISupplierMasterRepository, SupplierMasterRepository>();
            return services;
        }
    }
}
