using Microsoft.Extensions.DependencyInjection;

using Servicenear.DataCore.Repository;
using Servicenear.DataCore.IRepository;

namespace Servicenear.BussinessCore
{
    public static class IServiceCollectionExtension
    {
        public static IServiceCollection AddRepositoryDependencies(this IServiceCollection services)
        {
            //Always use Transient for multi threading purpose
            services.AddTransient(typeof(IMbillRepository), typeof(MbillRepository));
            services.AddTransient(typeof(IWorkOrderRepository), typeof(WorkOrderRepository));
            
            return services;
        }
    }
}
